namespace SharedKernel;

public class Error : FluentResults.Error, IEquatable<Error>
{
    public string Code { get; }
    public ErrorType Type { get; }
    
    public Error(string message, string code, ErrorType type) : base(message)
    {
        Code = code;
        Type = type;
        
        WithMetadata("Code", code);
        WithMetadata("Type", type);
    }
    
    public bool Equals(Error? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Code == other.Code;
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((Error)obj);
    }
    
    public override int GetHashCode()
    {
        return Code.GetHashCode();
    }
}