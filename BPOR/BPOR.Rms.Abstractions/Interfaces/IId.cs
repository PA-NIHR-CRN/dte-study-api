namespace BPOR.Rms.Abstractions.Interfaces;

public interface IId<out T>
{
    T Id { get; }
}