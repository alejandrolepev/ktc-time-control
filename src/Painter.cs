#if IL2CPP
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
#endif
using UnityEngine;

namespace KtcTimeControl
{
    public static class Painter
    {
#if IL2CPP
        private const float Fringe = 0.5f;
        private const int MaximumArcSteps = 12;
        private static readonly float[] DirectionX = new float[4 * (MaximumArcSteps + 1)];
        private static readonly float[] DirectionY = new float[4 * (MaximumArcSteps + 1)];
        private static readonly Dictionary<int, Il2CppStructArray<UnityEngine.Color>> Buffers = new Dictionary<int, Il2CppStructArray<UnityEngine.Color>>();
        private static float _left;
        private static float _top;
        private static float _width;
        private static float _height;
        private static float _radius;
        private static int _points;

        public static void Draw(Rect area, Texture2D texture, Color color, float radius = 0f, float edge = 0f)
        {
            _left = area.x;
            _top = area.y;
            _width = area.width;
            _height = area.height;
            if (_width <= 0f || _height <= 0f || color.a <= 0f || !Prepare(texture))
            {
                return;
            }
            _radius = Mathf.Min(radius, Mathf.Min(_width, _height) / 2f);
            if (_radius <= 0f && edge <= 0f)
            {
                Quad(0f, 0f, 1f, 1f, color);
                return;
            }

            SetDirections();
            Color clear = color;
            clear.a = 0f;
            float soft = _radius > 0f ? Fringe : 0f;
            GL.Begin(GL.TRIANGLES);
            if (soft > 0f)
            {
                Ring(-soft, clear, soft, color);
            }
            if (edge > 0f)
            {
                float inner = Mathf.Max(soft, edge - soft);
                Ring(soft, color, inner, color);
                if (soft > 0f)
                {
                    Ring(inner, color, edge + soft, clear);
                }
            }
            else
            {
                GL.Color(color);
                for (int i = 1; i < _points - 1; i++)
                {
                    Vertex(0, soft);
                    Vertex(i, soft);
                    Vertex(i + 1, soft);
                }
            }
            GL.End();
        }

        public static void DrawTiled(Rect area, Texture2D texture, Rect coordinates, Color color)
        {
            if (!Prepare(texture))
            {
                return;
            }
            _left = area.x;
            _top = area.y;
            _width = area.width;
            _height = area.height;
            Quad(coordinates.xMin, coordinates.yMin, coordinates.xMax, coordinates.yMax, color);
        }

        public static void Upload(Texture2D texture, Color[] pixels)
        {
            if (!Buffers.TryGetValue(pixels.Length, out Il2CppStructArray<UnityEngine.Color> buffer))
            {
                buffer = new Il2CppStructArray<UnityEngine.Color>(pixels.Length);
                Buffers[pixels.Length] = buffer;
            }
            MemoryMarshal.Cast<Color, UnityEngine.Color>(pixels.AsSpan()).CopyTo(buffer.AsSpan());
            texture.SetPixels(buffer);
            texture.Apply();
        }

        private static bool Prepare(Texture2D texture)
        {
            Material material = GUI.blendMaterial;
            material.mainTexture = texture;
            return material.SetPass(0);
        }

        private static void Quad(float u0, float v0, float u1, float v1, Color color)
        {
            GL.Begin(GL.QUADS);
            GL.Color(color);
            GL.TexCoord2(u0, v1);
            GL.Vertex3(_left, _top, 0f);
            GL.TexCoord2(u1, v1);
            GL.Vertex3(_left + _width, _top, 0f);
            GL.TexCoord2(u1, v0);
            GL.Vertex3(_left + _width, _top + _height, 0f);
            GL.TexCoord2(u0, v0);
            GL.Vertex3(_left, _top + _height, 0f);
            GL.End();
        }

        private static void SetDirections()
        {
            int steps = _radius > 0f ? Mathf.Clamp(Mathf.CeilToInt(_radius), 3, MaximumArcSteps) : 0;
            _points = 0;
            for (int corner = 0; corner < 4; corner++)
            {
                for (int step = 0; step <= steps; step++)
                {
                    float angle = (corner + (steps > 0 ? step / (float)steps : 0.5f)) * Mathf.PI / 2f;
                    float x = Mathf.Cos(angle);
                    float y = Mathf.Sin(angle);
                    DirectionX[_points] = steps > 0 ? x : Mathf.Sign(x);
                    DirectionY[_points] = steps > 0 ? y : Mathf.Sign(y);
                    _points++;
                }
            }
        }

        private static void Ring(float from, Color fromColor, float to, Color toColor)
        {
            UnityEngine.Color first = fromColor;
            UnityEngine.Color second = toColor;
            for (int i = 0; i < _points; i++)
            {
                int next = (i + 1) % _points;
                GL.Color(first);
                Vertex(i, from);
                Vertex(next, from);
                GL.Color(second);
                Vertex(next, to);
                Vertex(next, to);
                Vertex(i, to);
                GL.Color(first);
                Vertex(i, from);
            }
        }

        private static void Vertex(int index, float inset)
        {
            int corner = index / (_points / 4);
            float reach = _radius - inset;
            float x = (corner == 0 || corner == 3 ? _width - _radius : _radius) + DirectionX[index] * reach;
            float y = (corner < 2 ? _height - _radius : _radius) + DirectionY[index] * reach;
            GL.TexCoord2(x / _width, 1f - y / _height);
            GL.Vertex3(_left + x, _top + y, 0f);
        }
#else
        public static void Draw(Rect area, Texture2D texture, Color color, float radius = 0f, float edge = 0f)
        {
            GUI.DrawTexture(area, texture, ScaleMode.StretchToFill, true, 0f, color, edge, radius);
        }

        public static void DrawTiled(Rect area, Texture2D texture, Rect coordinates, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTextureWithTexCoords(area, texture, coordinates);
            GUI.color = previous;
        }

        public static void Upload(Texture2D texture, Color[] pixels)
        {
            texture.SetPixels(pixels);
            texture.Apply();
        }
#endif
    }
}
