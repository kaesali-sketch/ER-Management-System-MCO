namespace ERSystem.ADTs;

public class Stack<T>
{
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
        }
    }

    private Node? top;
    private int count;

    public int Count => count;

    public bool IsEmpty()
    {
        return count == 0;
    }

    public void Push(T item)
    {
         Node newNode = new Node(item);   // 1. make the new node
         newNode.Next = top;              // 2. link it to the old top
         top = newNode;                   // 3. it becomes the new top
         count++;                         //    one more item in the stack
    }

    public T Pop()
    {
        // TODO
        throw new NotImplementedException();
    }

    public T Peek()
    {
        // TODO
        throw new NotImplementedException();
    }
}