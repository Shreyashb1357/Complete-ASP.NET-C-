using System.Diagnostics;
using System.Diagnostics.Tracing;

namespace Stack;

public class Simplestack<E> : Stackwrite<E>, Stackreader<E> 
{
    class Node
    {
        internal E element;
        internal Node below;
        public Node Skip(int count)
        {
            Node n = this;
            for (int i = 0; i < count; ++i)
                n = n.below;
            return n;
        }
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

    public Iterator GetEnumerator()
    {
        return new Iterator(this);
    }

    public struct Iterator(Simplestack<E> ss)
    {
        private Node next = ss.top;
        public E current { get; private set; }

        public bool MoveNext()
        {
            if (next != null)
            {
                current = next.element;
                next = next.below;
                return true;
            }
            return false;
        }
    }
    
    public E this[int index]
    {
        get { return top.Skip(index).element; }
        set { top.Skip(index).element = value; }
    }
}