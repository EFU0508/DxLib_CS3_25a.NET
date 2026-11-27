from __future__ import annotations

import hashlib
import json
import re
from collections import Counter
from pathlib import Path


ROOT = Path(__file__).resolve().parent
DXLIB_DIR = ROOT.parents[1] / "DxLib_VC3_25a" / "DxLibFile"
DLX_HEADER = DXLIB_DIR / "DxLib.h"
WIN_HEADER = DXLIB_DIR / "DxFunctionWin.h"
OUTPUT_CPP = ROOT / "DxLibNative.Generated.cpp"
CATALOG_JSON = ROOT / "DxLibNative.Catalog.json"


def read_header(path: Path) -> str:
    return path.read_bytes().decode("cp932", errors="replace")


def strip_comments(text: str) -> str:
    text = re.sub(r"/\*.*?\*/", " ", text, flags=re.DOTALL)
    text = re.sub(r"//.*?$", " ", text, flags=re.MULTILINE)
    return text


def remove_default_params(text: str) -> str:
    while True:
        match = re.search(r"\bDEFAULTPARAM\s*\(", text)
        if not match:
            return text

        start = match.start()
        open_index = text.find("(", start)
        depth = 0
        end = open_index
        for index in range(open_index, len(text)):
            char = text[index]
            if char == "(":
                depth += 1
            elif char == ")":
                depth -= 1
                if depth == 0:
                    end = index
                    break

        if end == open_index:
            return text
        text = text[:start] + " " + text[end + 1:]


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
        char = text[index]
        if char == "(":
            depth += 1
        elif char == ")":
            depth -= 1
            if depth == 0:
                return index
    return -1


def normalize_type(type_text: str) -> str:
    type_text = re.sub(r"\s+", " ", type_text).strip()
    return type_text


def parse_callback_arg(arg: str) -> tuple[str, str, str] | None:
    match = re.match(
        r"(?s)^\s*(.*?)\(\s*\*\s*([A-Za-z_]\w*)?\s*\)\s*\((.*)\)\s*$",
        arg,
    )
    if not match:
        return None

    return_type = normalize_type(match.group(1))
    callback_name = match.group(2) or "callback"
    callback_args_text = match.group(3).strip()
    callback_args: list[str] = []

    if callback_args_text and callback_args_text != "void":
        for callback_arg in split_top_level(callback_args_text):
            callback_args.append(normalize_type(callback_arg))

    ctype = f"{return_type} (*{callback_name})({', '.join(callback_args) if callback_args else 'void'})"
    return callback_name, ctype, "void"


def parse_argument(arg: str) -> tuple[str, str] | None:
    arg = remove_default_params(normalize_type(arg))
    if not arg or arg == "void":
        return None

    callback = parse_callback_arg(arg)
    if callback:
        name, ctype, _ = callback
        return name, ctype

    match = re.match(r"^(.*?)([A-Za-z_]\w*)$", arg)
    if not match:
        name = "arg"
        ctype = arg
        return name, ctype

    type_text = normalize_type(match.group(1))
    name = match.group(2)
    if not type_text:
        type_text = "int"
        name = match.group(2)
    ctype = type_text

    if re.search(r"[A-Za-z_]\w*\s*\[\s*\]", arg):
        ctype = arg
    return name, ctype


def split_decl_args(args_text: str) -> list[str]:
    if not args_text or args_text.strip() == "void":
        return []

    items = split_top_level(args_text)
    if items and items[-1].strip() == "...":
        items = items[:-1]
    if items and items[-1].strip().endswith("..."):
        items[-1] = items[-1].strip()[:-3].rstrip(" ,")
    return [item for item in items if item]


def parse_declaration(declaration: str) -> dict | None:
    declaration = remove_default_params(normalize_type(declaration))
    declaration = re.sub(r"\s+", " ", declaration).strip()

    open_index = declaration.find("(")
    if open_index < 0:
        return None

    close_index = find_matching(declaration, open_index)
    if close_index < 0:
        return None

    head = declaration[:open_index].strip()
    name_match = re.search(r"([A-Za-z_]\w*)\s*$", head)
    if not name_match:
        return None

    name = name_match.group(1)
    return_type = normalize_type(head[:name_match.start()].strip())
    if not return_type:
        return_type = "int"

    args_text = declaration[open_index + 1:close_index]
    args_text = remove_default_params(args_text)
    raw_args = split_decl_args(args_text)

    arguments: list[tuple[str, str]] = []
    for raw_index, raw_arg in enumerate(raw_args):
        parsed = parse_argument(raw_arg)
        if parsed:
            name_arg, ctype = parsed
            if name_arg in {item[0] for item in arguments}:
                name_arg = f"{name_arg}_{raw_index}"
            arguments.append((name_arg, ctype))

    has_varargs = "..." in declaration
    return {
        "name": name,
        "return": return_type,
        "arguments": arguments,
        "varargs": has_varargs,
        "declaration": declaration,
    }


def extract_declarations() -> list[dict]:
    combined = "\n".join(
        strip_comments(read_header(path))
        for path in (DLX_HEADER, WIN_HEADER)
    )
    matches = re.findall(r"(?ms)^extern\s+(.+?)\s*;", combined)

    declarations: list[dict] = []
    for declaration in matches:
        declaration = declaration.strip()
        parsed = parse_declaration(declaration)
        if parsed:
            declarations.append(parsed)
    return declarations


def signature_key(declaration: dict) -> tuple[str, tuple[str, ...]]:
    return (
        declaration["return"],
        tuple(arg_type for _, arg_type in declaration["arguments"]),
    )


def c_export_name(name: str, count: int, index: int) -> str:
    if count == 1:
        return f"dxn_{name}"
    return f"dxn_{name}__{index}"


def return_statement(return_type: str) -> str:
    if return_type == "void":
        return ""
    if "*" in return_type:
        return "return nullptr;"
    if re.match(r"^(float|double|LONGLONG|ULONGLONG|DWORD_PTR|size_t)\b", return_type):
        return "return {}; "
    return "return {};"


def cpp_signature(declaration: dict) -> tuple[str, str]:
    arguments = []
    for arg_name, arg_type in declaration["arguments"]:
        arguments.append(f"{arg_type} {arg_name}")
    signature = ", ".join(arguments) if arguments else "void"
    return declaration["return"], signature


def extract_inline_functions() -> list[dict]:
    text = strip_comments(read_header(DLX_HEADER))
    pattern = re.compile(
        r"(?ms)^\s*__inline\s+([A-Za-z_]\w*(?:\s+[A-Za-z_*&]+)?)"
        r"\s+([A-Za-z_]\w*)\s*\((.*?)\)\s*\{"
    )
    inline_functions: list[dict] = []

    for match in pattern.finditer(text):
        return_type = normalize_type(match.group(1))
        name = match.group(2)
        arguments: list[tuple[str, str]] = []

        for raw_index, raw_arg in enumerate(split_top_level(match.group(3))):
            parsed = re.match(r"(?s)^(.+?)([A-Za-z_]\w*)$", raw_arg.strip())
            if not parsed:
                continue
            type_text = normalize_type(parsed.group(1))
            arg_name = parsed.group(2)
            type_text = re.sub(r"^const\s+", "", type_text)
            type_text = re.sub(r"[&*]\s*$", "", type_text).strip()
            if not type_text:
                continue
            arguments.append((arg_name, type_text))

        inline_functions.append({
            "name": name,
            "return": return_type,
            "arguments": arguments,
        })

    return list({item["name"]: item for item in inline_functions}.values())


def extract_struct_names() -> list[str]:
    text = strip_comments(read_header(DLX_HEADER))
    names: list[str] = []
    pattern = re.compile(r"(?ms)^typedef\s+struct\s+[A-Za-z_]\w*\s*\{.*?\}\s*([^;]+);")
    for match in pattern.finditer(text):
        tail = match.group(1)
        aliases = split_top_level(tail)
        if aliases:
            primary = re.search(r"([A-Za-z_]\w*)", aliases[0])
            if primary:
                names.append(primary.group(1))
    if "IPDATA_IPv6" not in names:
        names.append("IPDATA_IPv6")
    names = list(dict.fromkeys(names))
    return names


def extract_constant_names() -> list[str]:
    text = strip_comments(read_header(DLX_HEADER))
    names = re.findall(r"(?m)^#define\s+([A-Za-z_]\w*)\s+", text)
    return names


def extract_numeric_constants() -> list[tuple[str, str, str]]:
    text = strip_comments(read_header(DLX_HEADER))
    constants: list[tuple[str, str, str]] = []

    for match in re.finditer(
        r"(?m)^#define[ \t]+([A-Za-z_]\w*)[ \t]+(.+)$",
        text,
    ):
        name = match.group(1)
        expression = match.group(2).strip()
        expression = re.sub(r"[ \t]+//.*$", "", expression).strip()

        if expression.startswith(("#", "typedef ", "extern ", "struct ", "char", "int", "void")):
            continue
        if "(" in expression and re.match(r"^[A-Za-z_][A-Za-z0-9_]*\s*\(", expression):
            continue
        if '"' in expression or "'" in expression or expression.startswith("L\""):
            continue
        if not re.search(r"[0-9A-Za-z_.]", expression):
            continue

        is_float = bool(re.search(r"\d(?:\.\d*)?[fF]\b|\bDX_PI_F\b|\bDEFAULT_FOV\b", expression))
        ctype = "double" if is_float else "long long"
        constants.append((name, expression, ctype))

    unique = list(dict.fromkeys((name, expression, ctype) for name, expression, ctype in constants))
    return unique


declarations = extract_declarations()
windows_only_excluded_names = {
    "MailApp_Send",
    "MailApp_SendWithStrLen",
}
declarations = [
    declaration
    for declaration in declarations
    if declaration["name"] not in windows_only_excluded_names
]
names = Counter(declaration["name"] for declaration in declarations)

seen: dict[tuple[str, tuple[str, ...]], int] = {}
name_indexes: Counter[str] = Counter()
generated: list[dict] = []

for declaration in declarations:
    key = signature_key(declaration)
    unique_key = (declaration["name"], key)
    if unique_key in seen:
        continue
    seen[unique_key] = 1

    name_indexes[declaration["name"]] += 1
    declaration["export_name"] = c_export_name(
        declaration["name"],
        names[declaration["name"]],
        name_indexes[declaration["name"]],
    )
    generated.append(declaration)

lines = [
    "// Generated by Generate-DxLibNative.py. Do not edit directly.",
    '#include "DxLib.h"',
    "",
    "#define DXNATIVE_API extern \"C\" __declspec(dllexport)",
    "",
]

for declaration in generated:
    return_type = declaration["return"]
    export_name = declaration["export_name"]
    arg_signature = []
    call_args = []

    for arg_name, arg_type in declaration["arguments"]:
        if f"(*{arg_name})" in arg_type:
            arg_signature.append(arg_type)
        else:
            arg_signature.append(f"{arg_type} {arg_name}")
        call_args.append(arg_name)

    lines.append(
        f'DXNATIVE_API {return_type} __cdecl {export_name}('
        + (",\n    ".join(arg_signature) if arg_signature else "void")
        + ")"
    )
    lines.append("{")

    call = f"DxLib::{declaration['name']}(" + ", ".join(call_args) + ")"
    if return_type == "void":
        lines.append(f"    {call};")
    else:
        lines.append(f"    return {call};")
    lines.append("}")
    lines.append("")

inline_functions = extract_inline_functions()
for declaration in inline_functions:
    return_type = declaration["return"]
    export_name = f'dxn_{declaration["name"]}'
    arg_signature = []
    call_args = []

    for arg_name, arg_type in declaration["arguments"]:
        arg_signature.append(f"{arg_type} {arg_name}")
        call_args.append(arg_name)

    lines.append(
        f'DXNATIVE_API {return_type} __cdecl {export_name}('
        + (",\n    ".join(arg_signature) if arg_signature else "void")
        + ")"
    )
    lines.append("{")
    call = f"DxLib::{declaration['name']}(" + ", ".join(call_args) + ")"
    lines.append(f"    return {call};")
    lines.append("}")
    lines.append("")

struct_names = extract_struct_names()
for struct_name in struct_names:
    lines.append(
        f'DXNATIVE_API int __cdecl dxn_GetNativeSizeOf{struct_name}(void)'
    )
    lines.append("{")
    namespace_prefix = "" if struct_name in ("WAVEFORMATEX", "WAVEFORMAT") else "DxLib::"
    lines.append(f"    return static_cast<int>(sizeof({namespace_prefix}{struct_name}));")
    lines.append("}")
    lines.append("")

numeric_constants = extract_numeric_constants()
for constant_name, expression, ctype in numeric_constants:
    lines.append(
        f'DXNATIVE_API {ctype} __cdecl dxn_const_{constant_name}(void)'
    )
    lines.append("{")
    lines.append(f"    return static_cast<{ctype}>({expression});")
    lines.append("}")
    lines.append("")

catalog = {
    "source": str(DXLIB_DIR),
    "dxlib_version": "3.25a",
    "declaration_count": len(declarations),
    "generated_declaration_count": len(generated),
    "varargs_count": sum(1 for item in declarations if item["varargs"]),
    "inline_function_count": len(inline_functions),
    "inline_functions": [
        {
            "name": item["name"],
            "export_name": f'dxn_{item["name"]}',
            "return": item["return"],
            "arguments": [
                {"name": arg_name, "type": arg_type}
                for arg_name, arg_type in item["arguments"]
            ],
        }
        for item in inline_functions
    ],
    "constant_count": len(extract_constant_names()),
    "numeric_constant_export_count": len(numeric_constants),
    "struct_count": len(struct_names),
    "declarations": [
        {
            "name": item["name"],
            "export_name": item["export_name"],
            "return": item["return"],
            "arguments": [
                {"name": arg_name, "type": arg_type}
                for arg_name, arg_type in item["arguments"]
            ],
            "varargs": item["varargs"],
        }
        for item in generated
    ],
    "struct_names": struct_names,
    "constant_names": extract_constant_names(),
    "numeric_constants": [
        {"name": name, "type": ctype, "expression": expression}
        for name, expression, ctype in numeric_constants
    ],
}

OUTPUT_CPP.write_text("\n".join(lines), encoding="utf-8-sig")
CATALOG_JSON.write_text(
    json.dumps(catalog, ensure_ascii=False, indent=2),
    encoding="utf-8",
)

print(
    f"Generated {len(generated)} exports: "
    f"{len(struct_names)} structures, "
    f"{len(catalog['constant_names'])} constants"
)
