namespace FanCLI.Core
{
    public abstract class ElementBase
    {
        public ElementBase? Parent = null;
        public List<ElementBase> Children { get; private set; } = new();
        public int ZIndex = 0;
        public int RelativeRowNumber;
        public int RelativeColumnNumber; 
        public float RelativeWidth;
        public float RelativeHeight;
        public int StartRowNumber
        {
            get; 
            set
            {
                field = value;
                UpdateDerivedValues();
            }
        }
        public int StartColumnNumber
        {
            get; 
            set
            {
                field = value;
                UpdateDerivedValues();
            }
        }
        public int Width
        {
            get; 
            set
            {
                field = value;
                UpdateDerivedValues();
            }
        }
        public int Height
        {
            get; 
            set
            {
                field = value;
                UpdateDerivedValues();
            }
        }
        // Derived Values
        public int EndRowNumber { get; private set; }
        public int EndColumnNumber { get; private set; }
        public ElementBase()
        {
            // default size for an element.  
            // Elements of a container will have these values immediately overwritten, so we provide a paramaterless constructor for convenience
            StartColumnNumber = 0;
            StartRowNumber = 0;
            Width = 50;
            Height = 10;
            UpdateDerivedValues();
        }

        public ElementBase(int startColumnNumber, int startRowNumber, int width, int height)
        {
            StartColumnNumber = startColumnNumber;
            StartRowNumber = startRowNumber;
            Width = width;
            Height = height;
            UpdateDerivedValues();
        }

        public virtual void AddChild(ElementBase newElement)
        {
            // this method ensures that elements remain organized according to the following precedence: ZIndex, StartColumnNumber, StartRowNumber
            int index = 0;
            while (index < Children.Count && Children[index].ZIndex < newElement.ZIndex)
            {
                index++;
            }
            while (index < Children.Count && Children[index].StartRowNumber < newElement.StartRowNumber)
            {
                index++;
            }
            while (index < Children.Count && Children[index].StartColumnNumber < newElement.StartColumnNumber)
            {
                index++;
            }
            Children.Insert(index, newElement);
        }

        public void UpdateDerivedValues()
        {
            EndColumnNumber = StartColumnNumber + Width;
            EndRowNumber = StartRowNumber + Height;
        }

        public void FullRenderOnBuffer(char[] buffer, int rowNumber)
        {
            if (StartRowNumber > rowNumber || EndRowNumber <= rowNumber)
            {
                return;
            }
            RenderSelfOnBuffer(buffer, rowNumber);
            foreach (var child in Children)
            {
                FullRenderOnBuffer(buffer, rowNumber);
            }
        }

        protected abstract void RenderSelfOnBuffer(char[] buffer, int rowNumber);

        public override string ToString()
        {
            string result = $"Element Type: {GetType()}";
            result += $"\nStart Row Number: {StartRowNumber}";
            result += $"\nStart Column Number: {StartColumnNumber}";
            result += $"\nWidth: {Width}";
            result += $"\nHeight: {Height}";
            result += $"\nEnd Row Number: {EndRowNumber}";
            result += $"\nEnd Column Number: {EndColumnNumber}";
            return result;
        }
    }
}