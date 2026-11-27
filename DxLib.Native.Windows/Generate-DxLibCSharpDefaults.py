from __future__ import annotations

import re
from pathlib import Path


ROOT = Path(__file__).resolve().parent
DXLIB_HEADER = ROOT.parents[1] / "DxLib_VC3_25a" / "DxLibFile" / "DxLib.h"
DX_CSHARP = ROOT.parent / "DxLib.NET" / "DX.cs"


def read_header() -> str:
    text = DXLIB_HEADER.read_bytes().decode("cp932", errors="replace")
    text = re.sub(r"/\*.*?\*/", " ", text, flags=re.DOTALL)
    text = re.sub(r"//.*?$", " ", text, flags=re.MULTILINE)
    return text


def split_top_level(text: str, separator: str = ",") -> list[str]:
    result: list[str] = []
    start = 0
    depth = 0
    for index, char in enumerate(text):
        if char in "(<[{":
            depth += 1
        elif char in ")>]}":
            depth -= 1
        elif char == separator and depth == 0:
            result.append(text[start:index].strip())
            start = index + 1
    result.append(text[start:].strip())
    return [item for item in result if item]


def find_matching(text: str, open_index: int) -> int:
    depth = 0
    for index in range(open_index, len(text)):
        if text[index] == "(":
            depth += 1
        elif text[index] == ")":
            depth -= 1
            if depth == 0:
                return index
    return -1


def csharp_default(expression: str, parameter: str) -> str | None:
    expression = re.sub(r"\s+", " ", expression.strip())
    parameter_type = re.match(r"^(?:\[.*?\]\s*)?([A-Za-z_]\w*(?:\?)?)", parameter.strip())
    type_name = parameter_type.group(1) if parameter_type else ""

    if expression == "NULL":
        if type_name == "nint":
            return "0"
        if type_name == "nuint":
            return "0u"
        return "null"
    if expression == "TRUE":
        return "TRUE"
    if expression == "FALSE":
        return "FALSE"
    if expression.startswith("ULL_PARAM"):
        match = re.search(r"(?:0[xX][0-9A-Za-z]+|\d+)", expression)
        if match:
            value = match.group(0)
            if value.lower().startswith("0x"):
                return value.lower() + "UL"
            return value + "UL"
        return None
    if expression == "0xffffffff":
        return "0xffffffffu" if type_name in {"uint", "nuint"} else "0xffffffff"

    if re.fullmatch(r"-?\d+\.\d*[fF]?|-?\d+[fF]", expression):
        if type_name == "float" and not expression.lower().endswith("f"):
            return expression + "f"
        return expression
    if re.fullmatch(r"-?\d+", expression):
        if type_name in {"uint", "nuint"} and not expression.startswith("-"):
            return expression + "u"
        return expression

    if re.fullmatch(r"[A-Za-z_]\w*", expression):
        return expression

    return None


header = read_header()
pattern = re.compile(r"^extern\s+(.+?)\s*;", re.MULTILINE | re.DOTALL)
defaults: dict[str, list[tuple[int, str]]] = {}

for declaration_match in pattern.finditer(header):
    declaration = declaration_match.group(1).replace("\n", " ").strip()
    open_index = declaration.find("(")
    if open_index < 0:
        continue
    close_index = find_matching(declaration, open_index)
    if close_index < 0:
        continue

    head = declaration[:open_index].strip()
    name_match = re.search(r"([A-Za-z_]\w*)\s*$", head)
    if not name_match:
        continue
    function_name = name_match.group(1)
    args_text = declaration[open_index + 1:close_index]

    function_defaults: list[tuple[int, str]] = []
    for arg_index, arg in enumerate(split_top_level(args_text)):
        default_match = re.search(
            r"DEFAULTPARAM\s*\(\s*=\s*(.*?)\)",
            arg,
        )
        if not default_match:
            continue
        function_defaults.append((arg_index, default_match.group(1).strip()))

    if function_defaults:
        defaults.setdefault(function_name, []).extend(function_defaults)


text = DX_CSHARP.read_text(encoding="utf-8-sig")
patched_method_count = 0
patched_parameter_count = 0
unmatched_names: list[str] = []

for function_name, function_defaults in defaults.items():
    method_start_pattern = re.compile(
        rf"(?m)^(\s*public\s+static\s+.+?\s+{re.escape(function_name)}\s*)\("
    )
    method_start_match = method_start_pattern.search(text)
    if not method_start_match:
        unmatched_names.append(function_name)
        continue

    prefix = method_start_match.group(1)
    open_index = method_start_match.end() - 1
    close_index = find_matching(text, open_index)
    if close_index < 0:
        unmatched_names.append(function_name)
        continue

    parameters = split_top_level(text[open_index + 1:close_index])
    changed = False

    for arg_index, expression in function_defaults:
        if arg_index >= len(parameters):
            continue
        parameter = parameters[arg_index]
        if "=" in parameter:
            continue
        csharp_value = csharp_default(expression, parameter)
        if csharp_value is None:
            continue
        parameters[arg_index] = f"{parameter} = {csharp_value}"
        changed = True
        patched_parameter_count += 1

    if not changed:
        continue

    replacement = prefix + "(" + ", ".join(parameters) + ")"
    text = text[:method_start_match.start()] + replacement + text[close_index + 1:]
    patched_method_count += 1

DX_CSHARP.write_text(text, encoding="utf-8-sig")
print(
    f"Patched {patched_parameter_count} parameters "
    f"on {patched_method_count} methods"
)
print(f"Header declarations with defaults: {len(defaults)}")
print(f"Methods not found: {len(unmatched_names)}")
