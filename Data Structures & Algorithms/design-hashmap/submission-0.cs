public class MyHashMap {
 private List<(int key, int value)>[] list;
    public MyHashMap() {
        list = new List<(int key, int value)>[10];
    }
    
public void Put(int key, int value)
{
    int index = key % 10;
    if (list[index] is null)
        list[index] = new List<(int key, int value)>();
    int i = list[index].FindIndex(x => x.key == key);
    if (i != -1)
        list[index][i] = (key, value);
    else
        list[index].Add((key, value));

}

public int Get(int key)
{
    int index= key % 10;
    if(list[index] is null)
        return -1;
    int i = list[index].FindIndex(x => x.key == key);
    if (i == -1)
        return -1;
    return list[index][i].value;
}

public void Remove(int key)
{
    int index = key % 10;
    if (list[index] is null)
        return;
    int i = list[index].FindIndex(x => x.key == key);
    if (i!=-1)
        list[index].RemoveAt(i);
}
}

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */