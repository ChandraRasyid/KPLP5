namespace tpmodul5_103082400003;
public class Program
{
    public static void Main(string[] args)
    {
        string nimSaya = "103082400003"; 
        DataGeneric<string> dataObj = new DataGeneric<string>(nimSaya);
        dataObj.PrintData();
    }
}