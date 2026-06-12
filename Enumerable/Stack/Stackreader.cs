namespace Stack;

public interface Stackreader<out E>
{
    public int Length { get; }
    public E Pop();
}