using System;
using UnityEngine;

namespace Net
{
    [Serializable]
    public struct Color32
    {
        public byte r;
        public byte g;
        public byte b;
        public byte a;
        public string hex;

        public Color32(byte r, byte g, byte b, byte a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
            hex = "";
        }

        public static bool operator ==(Color32 rhs, Color32 lhs)
        {
            return lhs.r == rhs.r && lhs.g == rhs.g && lhs.b == rhs.b && lhs.a == rhs.a;
        }

        public static bool operator !=(Color32 rhs, Color32 lhs)
        {
            return !(lhs == rhs);
        }

        public static bool operator ==(Color32 rhs, UnityEngine.Color32 lhs)
        {
            return lhs.r == rhs.r && lhs.g == rhs.g && lhs.b == rhs.b && lhs.a == rhs.a;
        }

        public static bool operator !=(Color32 rhs, UnityEngine.Color32 lhs)
        {
            return !(lhs == rhs);
        }

        public static implicit operator Color32(Color c)
        {
            return new Color32((byte)(Mathf.Clamp01(c.r) * 255f), (byte)(Mathf.Clamp01(c.g) * 255f), (byte)(Mathf.Clamp01(c.b) * 255f), (byte)(Mathf.Clamp01(c.a) * 255f));
        }

        public static implicit operator Color(Color32 c)
        {
            return new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
        }

        public static implicit operator Color32(UnityEngine.Color32 v)
        {
            string hex = ColorUtility.ToHtmlStringRGB(v);
            return new Color32(v.r, v.g, v.b, v.a) { hex = hex };
        }

        public static implicit operator Color32(UnityEngine.Color v)
        {
            string hex = ColorUtility.ToHtmlStringRGB(v);
            return new Color(v.r, v.g, v.b, v.a) { hex = hex };
        }

        public static implicit operator UnityEngine.Color32(Color32 c)
        {
            try
            {
                //不能局限于unity编辑器使用, 当程序编译出来也可以使用才对
                if (string.IsNullOrEmpty(c.hex))
                    return new UnityEngine.Color32(c.r, c.g, c.b, c.a);
                ColorUtility.TryParseHtmlString("#" + c.hex, out UnityEngine.Color color);//这里只限制在unity使用
                return color;
            }
            catch
            {
                return new UnityEngine.Color32(c.r, c.g, c.b, c.a);
            }
        }

        public static implicit operator UnityEngine.Color(Color32 c)
        {
            try
            {
                //不能局限于unity编辑器使用, 当程序编译出来也可以使用才对
                if (string.IsNullOrEmpty(c.hex))
                    return new UnityEngine.Color32(c.r, c.g, c.b, c.a);
                ColorUtility.TryParseHtmlString("#" + c.hex, out UnityEngine.Color color);//这里只限制在unity使用
                return color;
            }
            catch
            {
                return new UnityEngine.Color32(c.r, c.g, c.b, c.a);
            }
        }

        public static Color32 Lerp(Color32 a, Color32 b, float t)
        {
            t = Mathf.Clamp01(t);
            return new Color32((byte)(a.r + (b.r - a.r) * t), (byte)(a.g + (b.g - a.g) * t), (byte)(a.b + (b.b - a.b) * t), (byte)(a.a + (b.a - a.a) * t));
        }

        public static Color32 LerpUnclamped(Color32 a, Color32 b, float t)
        {
            return new Color32((byte)(a.r + (b.r - a.r) * t), (byte)(a.g + (b.g - a.g) * t), (byte)(a.b + (b.b - a.b) * t), (byte)(a.a + (b.a - a.a) * t));
        }

        public override string ToString()
        {
            return string.Format("RGBA({0}, {1}, {2}, {3})", new object[]
            {
                r,
                g,
                b,
                a
            });
        }

        public string ToString(string format)
        {
            return string.Format("RGBA({0}, {1}, {2}, {3})", new object[]
            {
                r.ToString(format),
                g.ToString(format),
                b.ToString(format),
                a.ToString(format)
            });
        }

        public override readonly bool Equals(object obj)
        {
            return obj is Color32 color &&
                   r == color.r &&
                   g == color.g &&
                   b == color.b &&
                   a == color.a &&
                   hex == color.hex;
        }

        public override readonly int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
