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

    [HttpPatch(nameof(UpdateFlaeskesteg))]
    public void UpdateFlaeskesteg([FromQuery] int sproedhed, bool smagerGodt)
    {
        var flaeskesteg = FlaeskestegDb.Flaeskestegs.FirstOrDefault(f => f.Sproedhed == sproedhed);
        if (flaeskesteg != null)
        {
            flaeskesteg.SmagerGodt = smagerGodt;
        }
    }
    
    // Delete by ID
    [HttpDelete(nameof(DeleteFlaeskesteg))]
    public void DeleteFlaeskesteg([FromQuery] int spreodhed)
    {
        var flaeskesteg = FlaeskestegDb.Flaeskestegs.FirstOrDefault(f => f.Sproedhed == spreodhed);
        if (flaeskesteg != null)
            FlaeskestegDb.Flaeskestegs.Remove(flaeskesteg);
    }
}