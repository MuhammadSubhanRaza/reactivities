
using Application.Activities.Command;
using Application.Activities.Queries;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class ActivitiesController() : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await Mediator.Send(new GetActivityList.Query());
    } 

    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivityById(string id)
    {
        return await Mediator.Send(new GetActivityDetails.Query(){Id=id});
    } 
    
    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(Activity activity)
    {
        return await Mediator.Send(new CreateActivity.Command(){Activity = activity});
    } 

     [HttpPut]
    public async Task<ActionResult<string>> EditActivity(Activity activity)
    {
        await Mediator.Send(new EditActivity.Command(){Activity = activity});
        return NoContent();
    } 
}
