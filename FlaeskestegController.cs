using Microsoft.AspNetCore.Mvc;

namespace serverdemo;

public static class FlaeskestegDb
{
    public static List<Flaeskesteg> Flaeskestegs = new();
}

public class FlaeskestegController : ControllerBase
{
    [HttpGet(nameof(GetFlaeskesteg))]
    public List<Flaeskesteg> GetFlaeskesteg()
    {
        return FlaeskestegDb.Flaeskestegs;
    }

    [HttpGet(nameof(CreateFlaeskesteg))]
    public void CreateFlaeskesteg([FromQuery]string spreodhed)
    {
        FlaeskestegDb.Flaeskestegs.Add(new Flaeskesteg()
        {
            Sproedhed = int.Parse(spreodhed),
            SmagerGodt = true
        });
    }
}

public class Flaeskesteg()
{
    public bool SmagerGodt { get; set; }
    public int Sproedhed { get; set; }
}