using System;

namespace GraphicDocumentRenderer
{
    public abstract class DrawableDecorator : IDrawable
    {
        protected IDrawable _wrappee;
        public DrawableDecorator(IDrawable wrappee) => _wrappee = wrappee;
        public virtual void Draw() => _wrappee.Draw();
    }

    public class BorderDecorator : DrawableDecorator
    {
        private int _borderWidth;
        public BorderDecorator(IDrawable wrappee, int borderWidth) : base(wrappee) => _borderWidth = borderWidth;
        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Рамка толщиной {_borderWidth}]");
        }
    }

    public class ShadowDecorator : DrawableDecorator
    {
        private int _shadowSize;
        public ShadowDecorator(IDrawable wrappee, int shadowSize) : base(wrappee) => _shadowSize = shadowSize;
        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Тень размером {_shadowSize}]");
        }
    }

    public class TransparencyDecorator : DrawableDecorator
    {
        private int _alpha;
        public TransparencyDecorator(IDrawable wrappee, int alpha) : base(wrappee) => _alpha = alpha;
        public override void Draw()
        {
            base.Draw();
            Console.Write($" [Прозрачность: {_alpha}/255]");
        }
    }
}