public class MyHashSet {
    private List<int>[] list;
    public MyHashSet() {
        list= new List<int>[10];
    }
    
    public void Add(int key)
    {
    int index = key % 10;
    if (list[index] is null)
        list[index] = new List<int>();
    if (!list[index].Contains(key))
        list[index].Add(key);
    }

public void Remove(int key)
    {
    int index = key % 10;
    if (list[index] != null)
        list[index].Remove(key);

    }

    public bool Contains(int key)
    {
     int index = key % 10;
     if(list[index] is null)
        return false;
     if(list[index].Contains(key))
        return true;
     return false;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */