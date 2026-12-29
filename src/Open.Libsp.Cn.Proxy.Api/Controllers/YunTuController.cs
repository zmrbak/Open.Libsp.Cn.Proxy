using MediatR;
using Microsoft.AspNetCore.Mvc;
using Open.Libsp.Cn.Proxy.Application.YunTu;
using Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetCardInfo;
using Open.Libsp.Cn.Proxy.Application.YunTu.Queries.GetReaderInfo;

namespace Open.Libsp.Cn.Proxy.Api.Controllers;

/// <summary>
/// 云图读者信息查询接口控制器。
/// <para>
/// 同时注册金盘与超星/LSP 两套路由前缀，两者指向完全相同的处理逻辑。
/// 控制器只负责接收参数并发送 MediatR Query，不直接调用缓存或 LSP。
/// </para>
/// </summary>
[ApiController]
// 兼容金盘客户端的历史路径。
[Route("YunTu/v1/JinPan")]
// 对接超星/LSP 的新路径。
[Route("YunTu/v1/Libsp")]
public class YunTuController : ControllerBase
{
    private readonly ISender _sender;

    public YunTuController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>按卡号查询读者信息（由 LSP 读者信息映射为云图格式；默认缓存 5 分钟）。</summary>
    /// <param name="cardMac">卡号。</param>
    /// <param name="useCache">是否读取缓存，默认 true；传 false 时跳过缓存读取直接查询后端，并将结果写入缓存。</param>
    [HttpGet("CardInfo")]
    [ProducesResponseType(typeof(YunTuResponse<YunTuReaderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(YunTuResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<YunTuResponse<YunTuReaderDto>>> GetCardInfo(
        [FromQuery(Name = "cardMac")] string? cardMac,
        [FromQuery(Name = "useCache")] bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        // 发送查询给 MediatR：ValidationBehavior -> Handler -> 云图网关（含缓存）。
        var response = await _sender.Send(new GetCardInfoQuery(cardMac, useCache), cancellationToken);
        return Ok(response);
    }

    /// <summary>按读者编号查询读者信息（由 LSP 读者信息映射为云图格式；默认缓存 5 分钟）。</summary>
    /// <param name="readerID">读者编号。</param>
    /// <param name="useCache">是否读取缓存，默认 true；传 false 时跳过缓存读取直接查询后端，并将结果写入缓存。</param>
    [HttpGet("ReaderInfo")]
    [ProducesResponseType(typeof(YunTuResponse<YunTuReaderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(YunTuResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<YunTuResponse<YunTuReaderDto>>> GetReaderInfo(
        [FromQuery(Name = "readerID")] string? readerID,
        [FromQuery(Name = "useCache")] bool useCache = true,
        CancellationToken cancellationToken = default)
    {
        var response = await _sender.Send(new GetReaderInfoQuery(readerID, useCache), cancellationToken);
        return Ok(response);
    }
}
