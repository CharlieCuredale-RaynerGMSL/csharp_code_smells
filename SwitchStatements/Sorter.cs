namespace SwitchStatements;

public enum SortKind
{
    Bubble,
    Quick,
    Insertion
}

public class Swapper
{
    public void Swap(int[] input, int index1, int index2) {
        int first = input[index1];
        int second = input[index2];
        input[index1] = second;
        input[index2] = first;
    }
}

public class InsertionSort
{
    public InsertionSort(Swapper swapper)
    {
        Swapper = swapper;
    }

    public Swapper Swapper { get; private set; }

    public int[] Sort(int[] input)
    {
        for (int i = 0; i < input.Length - 1; i++) {
            for(int j = i+1;j > 0;j--){
                if(input[j] < input[j-1]){
                    this.Swapper.Swap(input, j, j-1);
                }
            }
        }

        return input;
    }
}

public class Sorter
{
    private readonly Swapper _swapper = new Swapper();

    public int[] Sort(SortKind kind, int[] input)
    {
        switch(kind){
            case SortKind.Bubble:
                input = Bubble(input);
                break;
            case SortKind.Quick:
                input = Quick(input);
                break;
            case SortKind.Insertion:
                input = new InsertionSort(_swapper).Sort(input);
                break;
        }
        return input;
    }

    private int[] Quick(int[] input)
    {
        input = Quicksort(input, 0, input.Length - 1);
        return input;
    }

    private int[] Bubble(int[] input)
    {
        bool sorted = false;
        while(!sorted){
            sorted = true;
            for (int i = 0; i < input.Length - 1; i++) {
                if(input[i] > input[i+1]){
                    _swapper.Swap(input, i, i+1);
                    sorted = false;
                }
            }
        }

        return input;
    }

    private int[] Quicksort(int[] input, int left, int right) {
        int i = left, j = right;
        int pivot = input[(left + right) / 2];
        int k = i;
        while (k <= j) { 
            while (input[k] < pivot) 
                k++; 
            while (input[j] > pivot) 
                j--; 
            if (k <= j) {
                _swapper.Swap(input, k, j);
                k++;
                j--;
            } 
        }

        i = k;
        int index = i;
        if (left < index - 1){
            Quicksort(input, left, index - 1);
        }
        if (index < right){
            Quicksort(input, index, right);
        }
        return input;
    }
}