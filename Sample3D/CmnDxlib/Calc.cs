using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CmnDxlib
{
    public static class Calc
    {
        // 角度→ラジアン
        public static T DegreeToRadian<T>(T degrees) where T : struct, IConvertible
        {
            // Convert degrees to double for calculation
            double degreesAsDouble = Convert.ToDouble(degrees);
            double radiansAsDouble = degreesAsDouble * (Math.PI / 180.0);

            // Convert the result back to the original type
            return (T)Convert.ChangeType(radiansAsDouble, typeof(T));
        }

        // ラジアン→角度
        public static T RadianToDegree<T>(T radians) where T : struct, IConvertible
        {
            // Convert radians to double for calculation
            double radiansAsDouble = Convert.ToDouble(radians);
            double degreesAsDouble = radiansAsDouble * (180.0 / Math.PI);

            // Convert the result back to the original type
            return (T)Convert.ChangeType(degreesAsDouble, typeof(T));
        }

        /// ユークリッド除算（負数に対応した割り算）
        /// a ÷ b を「常に floor（下方向に丸め）」で返す
        /// </summary>
        public static int FloorDiv(int a, int b)
        {
            int div = a / b;
            int rem = a % b;
            if (rem != 0 && ((a ^ b) < 0)) // 符号が異なる場合は1つ下にずらす
                div--;
            return div;
        }

        /// <summary>
        /// ユークリッド剰余（0 ～ b-1 の範囲に収める）
        /// </summary>
        public static int Mod(int a, int b)
        {
            int rem = a % b;
            return (rem < 0) ? rem + b : rem;
        }

    }
}
