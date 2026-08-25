using Microsoft.AspNetCore.Mvc;

namespace serverdemo;

public class FlaeskestegController : ControllerBase
{
    [HttpGet(nameof(GetFlaeskesteg))]
    public List<Flaeskesteg> GetFlaeskesteg()
    {
        return FlaeskestegDb.Flaeskestegs;
    }

    [HttpPost(nameof(CreateFlaeskesteg))]
    public void CreateFlaeskesteg([FromQuery]string spreodhed)
    {
        FlaeskestegDb.Flaeskestegs.Add(new Flaeskesteg()
        {
            Sproedhed = int.Parse(spreodhed),
            SmagerGodt = true
        });
    }
}