using System.Diagnostics;
namespace HashSet.Lib;
public interface IHashSet<T> 
    where T : ISPSStudent, IEquatable<T>
{
    void Add(T value);
    bool IsPresent(T value);
    void Rebalance();
}

public interface ISPSStudent : IEquatable<ISPSStudent>
{
    string Name { get; }
    int Year { get; }
    string Tutor { get; }
}


public class SPSStudent : ISPSStudent, IEquatable<SPSStudent>
{
    public string Name { get; }
    public int Year { get; }
    public string Tutor { get; }

    public SPSStudent(string name, int year, string Tutor_initials)
    {
        Name = name;
        Year = year;
        Tutor = Tutor_initials;
    }
    public bool Equals(SPSStudent? other)
    {
        if (other == null)
        {
            return false;
        }
        return Name == other.Name && Year==other.Year && Tutor==other.Tutor;
    }
    public bool Equals(ISPSStudent? other)
    {
        return Equals((SPSStudent?) other);
    }

    public override string ToString()
    {
        return ($"name is {Name}, year is {Year}, tutor initials are {Tutor}");
    }
    public override int GetHashCode()
    {
        return (Name+Year+Tutor).GetHashCode();
    }
}

public class HashSet<T> : IHashSet<T>
    where T : ISPSStudent, IEquatable<T>
{
    private List<T>[] lists; // this is an array of lists, List<T[]> would be a list of arrays of type T
    internal int size;

    public HashSet(int Size=10)
    {
        size = Size;
        lists = new List<T>[size];
        for (int i = 0; i <size; i++)
        {
            lists[i] = new List<T>();
        }
    }
    public void Add(T Item)
    {
        if (!lists[Math.Abs(Item.GetHashCode())%size].Contains(Item))
        {
            lists[Math.Abs(Item.GetHashCode())%size].Add(Item);
        }
    }
    public bool IsPresent(T Item)
    {
        if (lists[Math.Abs(Item.GetHashCode())%size].Contains(Item))
        {
            return true;
        }
        return false;
    }
    public void Rebalance()
    {
        List<T>[] temp = lists;
        int newsize=size*2;
        lists = new List<T>[newsize];
        for (int i = 0; i <newsize; i++)
        {
            lists[i] = new List<T>();
        }
        foreach(List<T> item in temp)
        {
            foreach(T student in item)
            {
                lists[Math.Abs(student.GetHashCode())%newsize].Add(student);
            }
        }
        size = newsize;
    }
}

class Program
{
    static void Main()
    {
        SPSStudent alice = new SPSStudent("Alice", 9, "CAH");
        SPSStudent bob = new SPSStudent("Bob", 10, "TGH");
        SPSStudent charlie = new SPSStudent("Charlie", 12, "ADH");
        SPSStudent alice_duplicate = new SPSStudent("Alice", 9, "CAH");

        Debug.Assert(alice.Equals(alice_duplicate));
        Debug.Assert(!alice.Equals(bob));
        Debug.Assert(alice.GetHashCode() == alice_duplicate.GetHashCode());
        Debug.Assert(alice.GetHashCode() != bob.GetHashCode());
        HashSet<SPSStudent> hashset = new HashSet<SPSStudent>(10);
        hashset.Add(alice);
        hashset.Add(alice_duplicate);
        hashset.Add(bob);
        Debug.Assert(hashset.IsPresent(alice));
        Debug.Assert(hashset.IsPresent(bob));
        
        int sizebefore = hashset.size;
        hashset.Rebalance();
        int sizeafter = hashset.size;
        Debug.Assert(sizeafter == 2*sizebefore);
        Debug.Assert(hashset.IsPresent(alice));
    }
}