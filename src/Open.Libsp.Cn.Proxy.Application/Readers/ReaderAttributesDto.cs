namespace Open.Libsp.Cn.Proxy.Application.Readers;

/// <summary>
/// LSP 读者扩展属性（<c>userAttrs</c>）。
/// 云图 <c>department</c> 字段按 <c>CollegeDept → Department → Unit</c> 依次回退取值。
/// </summary>
public sealed class ReaderAttributesDto
{
    /// <summary>单位 ID。</summary>
    public long? UnitId { get; set; }

    /// <summary>单位名称。</summary>
    public string? Unit { get; set; }

    /// <summary>部门 ID。</summary>
    public long? DepartmentId { get; set; }

    /// <summary>部门名称。</summary>
    public string? Department { get; set; }

    /// <summary>职位 ID。</summary>
    public long? PositionId { get; set; }

    /// <summary>职位名称。</summary>
    public string? Position { get; set; }

    /// <summary>院系 ID。</summary>
    public long? CollegeDeptId { get; set; }

    /// <summary>院系名称（云图 department 首选字段）。</summary>
    public string? CollegeDept { get; set; }

    /// <summary>学年 ID。</summary>
    public long? CollegeYearId { get; set; }

    /// <summary>学年名称。</summary>
    public string? CollegeYear { get; set; }

    /// <summary>班级 ID。</summary>
    public long? CollegeClassId { get; set; }

    /// <summary>班级名称。</summary>
    public string? CollegeClass { get; set; }

    /// <summary>职务。</summary>
    public string? Job { get; set; }

    /// <summary>职务描述。</summary>
    public string? JobDesc { get; set; }
}
