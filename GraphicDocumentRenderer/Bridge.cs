using System;

namespace GraphicDocumentRenderer
{
    public interface IRenderingEngine
    {
        void BeginRender();
        void EndRender();
        void RenderRectangle(float x, float y, float width, float height);
        void RenderEllipse(float x, float y, float radiusX, float radiusY);
        void RenderLine(float x1, float y1, float x2, float y2);
    }

    public class ScreenRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("[Screen] Начало рендеринга");
        public void EndRender() => Console.WriteLine("[Screen] Конец рендеринга");
        public void RenderRectangle(float x, float y, float width, float height) => Console.WriteLine($"[Screen] Прямоугольник ({x},{y}) размер {width}x{height}");
        public void RenderEllipse(float x, float y, float radiusX, float radiusY) => Console.WriteLine($"[Screen] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");
        public void RenderLine(float x1, float y1, float x2, float y2) => Console.WriteLine($"[Screen] Линия от ({x1},{y1}) до ({x2},{y2})");
    }

    public class PrintRenderer : IRenderingEngine
    {
        public void BeginRender() => Console.WriteLine("[Print] Начало печати");
        public void EndRender() => Console.WriteLine("[Print] Конец печати");
        public void RenderRectangle(float x, float y, float width, float height) => Console.WriteLine($"[Print] Прямоугольник ({x},{y}) размер {width}x{height}");
        public void RenderEllipse(float x, float y, float radiusX, float radiusY) => Console.WriteLine($"[Print] Эллипс ({x},{y}) радиусы {radiusX},{radiusY}");
        public void RenderLine(float x1, float y1, float x2, float y2) => Console.WriteLine($"[Print] Линия от ({x1},{y1}) до ({x2},{y2})");
    }

    public abstract class GraphicObject : IDrawable
    {
        protected IRenderingEngine _engine;
        public GraphicObject(IRenderingEngine engine) => _engine = engine;
        public abstract void Draw();
        public abstract void Move(float dx, float dy);
    }

    public class Rectangle : GraphicObject
    {
        private float _x, _y, _width, _height;
        public Rectangle(IRenderingEngine engine, float x, float y, float width, float height) : base(engine) => (_x, _y, _width, _height) = (x, y, width, height);
        public override void Draw() => _engine.RenderRectangle(_x, _y, _width, _height);
        public override void Move(float dx, float dy) { _x += dx; _y += dy; Console.WriteLine($"[Bridge] Прямоугольник перемещён на ({dx}, {dy})"); }
    }

    public class Ellipse : GraphicObject
    {
        private float _x, _y, _radiusX, _radiusY;
        public Ellipse(IRenderingEngine engine, float x, float y, float radiusX, float radiusY) : base(engine) => (_x, _y, _radiusX, _radiusY) = (x, y, radiusX, radiusY);
        public override void Draw() => _engine.RenderEllipse(_x, _y, _radiusX, _radiusY);
        public override void Move(float dx, float dy) { _x += dx; _y += dy; Console.WriteLine($"[Bridge] Эллипс перемещён на ({dx}, {dy})"); }
    }

    public class Line : GraphicObject
    {
        private float _x1, _y1, _x2, _y2;
        public Line(IRenderingEngine engine, float x1, float y1, float x2, float y2) : base(engine) => (_x1, _y1, _x2, _y2) = (x1, y1, x2, y2);
        public override void Draw() => _engine.RenderLine(_x1, _y1, _x2, _y2);
        public override void Move(float dx, float dy) { _x1 += dx; _y1 += dy; _x2 += dx; _y2 += dy; Console.WriteLine($"[Bridge] Линия перемещена на ({dx}, {dy})"); }
    }
}