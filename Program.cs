using FanCLI.Examples;

namespace FanCLI
{
    public static class Program
    {
        public static void Main()
        {
            RenderManager renderManager = new();
            SandboxRoot root = new(10, 10, renderManager.RenderAreaWidth - 20, renderManager.RenderAreaHeight - 20);
            renderManager.RenderFromRoot(root);
            // RenderHelper.GetRenderBufferFromRootElement(root);
            // Console.WriteLine(root);
            Console.ReadKey();
        }
    }
}