namespace Zuh.Compiler.Utils {
    public class LineMap {
        private List<int> starts = [0];
        
        public LineMap(string text) {
            for (var i = 0; i < text.Length; i++)
                if (text[i] == '\n')
                    starts.Add(i + 1);
        }

        public (int Line, int Col) IndexToLineAndCol(int index) {
            var min = 0;
            var max = starts.Count;
   
            while (min + 1 < max) {
                var mid = (min + max) / 2;
                var startIndex = starts[mid];
   
                if (startIndex < index)
                    min = mid;
   
                else if (startIndex > index)
                    max = mid;
   
                else
                    return (mid, index - starts[mid]);
            }
   
            return (min, index - starts[min]);
        } 
    }
}