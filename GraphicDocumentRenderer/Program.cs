using System;

namespace GraphicDocumentRenderer
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Приспособленец");
            CharacterFactory factory = new CharacterFactory();
            Character h = factory.GetCharacter('H', "Arial", 12);
            Character e = factory.GetCharacter('e', "Arial", 12);
            Character l1 = factory.GetCharacter('l', "Arial", 12);
            Character l2 = factory.GetCharacter('l', "Arial", 12);
            Character o = factory.GetCharacter('o', "Arial", 12);
            Console.WriteLine("\nОтрисовка:");
            h.Draw(10, 10); e.Draw(25, 10); l1.Draw(35, 10); l2.Draw(42, 10); o.Draw(52, 10);
            factory.GetCharacter('H', "Arial", 12);
            Console.WriteLine($"\nУникальных символов: {factory.GetCount()}");
            Console.WriteLine("\n" + new string('-', 60) + "\n");

            Console.WriteLine("Заместитель");
            IImage image1 = new ImageProxy("landscape.jpg");
            Console.WriteLine("\nПервый вызов Draw() - загрузка:");
            image1.Draw();
            Console.WriteLine("\nВторой вызов Draw() - из кэша:");
            image1.Draw();
            Console.WriteLine($"\nРазмер: {image1.GetWidth()}x{image1.GetHeight()}");
            Console.WriteLine("\n" + new string('-', 60) + "\n");

            Console.WriteLine("Мост");
            Document screenDoc = new Document(new ScreenRenderer());
            Page page1 = screenDoc.CreatePage();
            page1.Add(new Rectangle(new ScreenRenderer(), 10, 20, 100, 50));
            page1.Add(new Ellipse(new ScreenRenderer(), 200, 150, 40, 30));
            page1.Add(new Line(new ScreenRenderer(), 0, 0, 300, 200));
            screenDoc.RenderAll();

            Console.WriteLine("\nДокумент с печатью:");
            Document printDoc = new Document(new PrintRenderer());
            Page page2 = printDoc.CreatePage();
            page2.Add(new Rectangle(new PrintRenderer(), 10, 20, 100, 50));
            page2.Add(new Ellipse(new PrintRenderer(), 200, 150, 40, 30));
            printDoc.RenderAll();
            Console.WriteLine("\n" + new string('-', 60) + "\n");

            Console.WriteLine("Декоратор");
            IDrawable rect = new Rectangle(new ScreenRenderer(), 50, 50, 80, 40);
            Console.WriteLine("Базовый:");
            rect.Draw();
            Console.WriteLine("\nС рамкой:");
            new BorderDecorator(rect, 3).Draw();
            Console.WriteLine("\nС рамкой и тенью:");
            new ShadowDecorator(new BorderDecorator(rect, 2), 5).Draw();
            Console.WriteLine("\nС рамкой, тенью и прозрачностью:");
            new TransparencyDecorator(new ShadowDecorator(new BorderDecorator(rect, 2), 4), 128).Draw();
            Console.WriteLine("\n\n" + new string('-', 60) + "\n");


        }
    }
}