//Task 3

//using System;

//namespace ColorProcessing.Models
//{
//    /// <summary>
//    /// Перелік базових кольорів для швидкого створення
//    /// </summary>
//    public enum ColorPreset
//    {
//        Red,
//        Green,
//        Blue,
//        Black,
//        White
//    }

//    public readonly struct RgbColor
//    {
//        public byte R { get; }
//        public byte G { get; }
//        public byte B { get; }

//        public RgbColor(byte r, byte g, byte b)
//        {
//            R = r;
//            G = g;
//            B = b;
//        }

//        /// <summary>
//        /// Статичний метод-фабрика для створення кольору з Enum
//        /// </summary>
//        public static RgbColor FromPreset(ColorPreset preset)
//        {
//            return preset switch
//            {
//                ColorPreset.Red => new RgbColor(255, 0, 0),
//                ColorPreset.Green => new RgbColor(0, 255, 0),
//                ColorPreset.Blue => new RgbColor(0, 0, 255),
//                ColorPreset.Black => new RgbColor(0, 0, 0),
//                ColorPreset.White => new RgbColor(255, 255, 255),
//                _ => new RgbColor(0, 0, 0)
//            };
//        }

//        public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";

//        public (double C, double M, double Y, double K) ToCmyk()
//        {
//            double rf = R / 255.0;
//            double gf = G / 255.0;
//            double bf = B / 255.0;

//            double k = 1 - Math.Max(rf, Math.Max(gf, bf));
//            if (k == 1) return (0, 0, 0, 1);

//            double c = (1 - rf - k) / (1 - k);
//            double m = (1 - gf - k) / (1 - k);
//            double y = (1 - bf - k) / (1 - k);

//            return (Math.Round(c, 2), Math.Round(m, 2), Math.Round(y, 2), Math.Round(k, 2));
//        }

//        public (double H, double S, double L) ToHsl()
//        {
//            double rf = R / 255.0;
//            double gf = G / 255.0;
//            double bf = B / 255.0;

//            double max = Math.Max(rf, Math.Max(gf, bf));
//            double min = Math.Min(rf, Math.Min(gf, bf));
//            double delta = max - min;

//            double l = (max + min) / 2;
//            double s = delta == 0 ? 0 : (l <= 0.5 ? delta / (max + min) : delta / (2 - max - min));

//            double h = 0;
//            if (delta != 0)
//            {
//                if (max == rf) h = ((gf - bf) / delta) % 6;
//                else if (max == gf) h = ((bf - rf) / delta) + 2;
//                else h = ((rf - gf) / delta) + 4;

//                h *= 60;
//                if (h < 0) h += 360;
//            }

//            return (Math.Round(h, 1), Math.Round(s, 2), Math.Round(l, 2));
//        }

//        public override string ToString() => $"RGB({R}, {G}, {B})";
//    }
//}

//// Використання:
//namespace ColorApp
//{
//    using ColorProcessing.Models; // Підключаємо наш простір імен

//    public class Program
//    {
//        public static void Main()
//        {
//            // Створення кольору через Enum
//            var myColor = RgbColor.FromPreset(ColorPreset.Red);

//            Console.WriteLine($"Обраний пресет: {myColor}");
//            Console.WriteLine($"HEX: {myColor.ToHex()}");

//            var (h, s, l) = myColor.ToHsl();
//            Console.WriteLine($"HSL: {h}°, {s * 100}%, {l * 100}%");
//        }
//    }
//}



