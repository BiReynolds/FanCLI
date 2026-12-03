using FanCLI.Core;

namespace FanCLI
{
    public class RenderManager
    {
        public int RenderAreaWidth;
        public int RenderAreaHeight;
        public RenderManager()
        {
            RenderAreaWidth = Console.WindowWidth;
            RenderAreaHeight = Console.WindowHeight;
        }

        public void RenderFromRoot(ElementBase root)
        {
            Console.Clear();
            string[] renderBuffer = GetRenderBufferFromRootElement(root);
            foreach (string line in renderBuffer)
            {
                Console.WriteLine(line);
            }
        }

        public string[] GetRenderBufferFromRootElement(ElementBase root)
        {
            int numLines = RenderAreaHeight;
            string[] renderBuffer = new string[numLines];
            for (int line = 0; line < numLines; line++)
            {
                string lineBuffer = GetRenderLineFromRootElement(root, line);
                renderBuffer[line] = lineBuffer;
            }
            return renderBuffer;
        }

        private string GetRenderLineFromRootElement(ElementBase root, int lineNumber)
        {
            char[] lineBuffer = Enumerable.Repeat(' ', RenderAreaWidth).ToArray();
            Console.WriteLine(lineBuffer.Length);
            root.FullRenderOnBuffer(lineBuffer, lineNumber);
            return new string(lineBuffer);
        }

        public static void WriteStringToBuffer(string text, char[] buffer)
        {
            for (int i = 0; i < text.Length; i++)
            {
                buffer[i] = text[i];
            }
        }
    }
}