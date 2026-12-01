using System.ComponentModel.DataAnnotations;
using FWGCentral;
using Microsoft.AspNetCore.Mvc;
using Service;
using Utilities.Logging;

namespace ExportAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExportController : ControllerBase
{
    protected IExportService _Service = null;
    protected Serilog.ILogger log = ExportLogger.Logger;
    public ExportController(IExportService service, IHttpContextAccessor accessor)
    {
        log = log.ForContext<ExportController>();
        this._Service = service;
    }

    [HttpGet("HeatDevices")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<HeatDevice>>> GetHeatDevices()
    {
        List<HeatDevice> devices = await _Service.GetHeatDevicesForExport();

        if (devices != null)
        {
            return Ok(devices);
        }

        return NotFound();
    }

    [HttpGet("ExportForDay/{Date}")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportForDay([Required] DateTime Date)
    {
        byte[] data = await _Service.ExportForDay(Date);

        if (data != null)
        {
            return new FileContentResult(
                data,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            )
            {
                FileDownloadName = $"Export_{Date:yyyyMMdd}.xlsx"
            };
        }

        return NotFound();
    }

    [HttpGet("ExportForInterval")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportForInterval(
        [FromQuery, Required] DateTimeOffset? from,
        [FromQuery, Required] DateTimeOffset? to,
        [FromQuery, Required] string? interval
    )
    {
        if (!from.HasValue || !to.HasValue || string.IsNullOrWhiteSpace(interval))
        {
            return BadRequest("The from, to, and interval query parameters are required.");
        }

        if (from.Value >= to.Value)
        {
            return BadRequest("'from' must be earlier than 'to'.");
        }

        byte[] data = await _Service.ExportForInterval(from.Value, to.Value, interval);

        return new FileContentResult(
            data,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        )
        {
            FileDownloadName =
                $"IntervalExport_{from.Value:yyyyMMddHHmmss}_{to.Value:yyyyMMddHHmmss}.xlsx"
        };
    }
}
