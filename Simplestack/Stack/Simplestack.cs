namespace Stack;

public class Simplestack<E> : Stackwrite<E>, Stackreader<E>
{
    class Node
    {
        internal E element;
        internal Node below;
    }

    public int Length { get; private set; }
    private Node top;


    public void Push(E item)
    {
        top = new Node { element = item, below = top };
        Length += 1;
    }
    
    public E Pop()
    {
        E item = top.element;
        top = top.below;
        Length -= 1;
        return item;
    }
}