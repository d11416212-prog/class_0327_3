using System;

public class Test
{
	public int Mid;
	public int Final;

	public Test(int m, int f)
	{
		Mid=m; 
		Final=f;
	}
	public void SetMid(int value)
	{
        Mid = value;
    }
    public void SetFinal(int value)
    {
        Final = value;
    }
    public int GetMid()
    {
        return this.Mid;
    }
    public int  GetFinal()
    {
        return Final;
    }
    public double GetAvg()
    {
        return (Mid + Final) / 2.0;
    }
}
