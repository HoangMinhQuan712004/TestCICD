using Dapper;
using System.Data;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Misa.Web.API.Middlewares;
using Misa.Web.API.Model;
using MISA.Web06.BL.Base;
using MISA.Web06.BL.Interface;
using MISA.Web06.BL.Services;
using MISA.Web06.Common;
using MISA.Web06.DL.Base;
using MISA.Web06.DL.Interface;

var builder = WebApplication.CreateBuilder(args);

// Dang ky MVC controller.
builder.Services.AddControllers();
// Dang ky Swagger de mo ta va test API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS cho frontend (Vite) goi API trong dev.
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173",
                "http://127.0.0.1:5173",
                "https://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Cau hinh format loi validate (400) dong nhat cho toan API.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value!.Errors
                    .Select(e => ToFriendlyVietnameseMessage(kvp.Key, e.ErrorMessage))
                    .ToArray());

        return new BadRequestObjectResult(new
        {
            userMsg = Resource1.Validation_InvalidInput,
            errors,
            traceId = context.HttpContext.TraceIdentifier
        });
    };
});

// Dang ky DI cho cac generic service/repository.
builder.Services.AddScoped(typeof(IBaseBL<>), typeof(BaseBL<>));
builder.Services.AddScoped(typeof(IBaseDL<>), typeof(BaseDL<>));

// Dang ky BL cu the cho tung entity de su dung validate rieng.
// Phai dang ky SAU generic de ghi de khi resolve IBaseBL<Customer>.
builder.Services.AddScoped<IBaseBL<Customer>, BLCustomer>();

// Dang ky DI cho WorkShift — override generic de su dung WorkShiftBL.
builder.Services.AddScoped<IWorkShiftBL, WorkShiftBL>();
builder.Services.AddScoped<IBaseBL<WorkShift>, WorkShiftBL>();

var app = builder.Build();

// Mapping ten cot snake_case <-> property PascalCase khi dung Dapper.
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Dapper cần TypeHandler để biết cách map TimeOnly thành parameter khi Insert/Update.
SqlMapper.AddTypeHandler(new TimeOnlyTypeHandler());

// Bat Swagger UI khi chay moi truong Development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Bat loi toan cuc truoc khi vao controller.
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();

app.UseCors("DevCors");

// Middleware phan quyen.
app.UseAuthorization();

// Map tat ca controller endpoint.
app.MapControllers();

app.Run();

static string ToFriendlyVietnameseMessage(string fieldKey, string originalMessage)
{
    var field = fieldKey.Split('.').LastOrDefault() ?? fieldKey;

    if (originalMessage.Contains("required", StringComparison.OrdinalIgnoreCase))
        return string.Format(Resource1.Validation_Required, field);

    if (originalMessage.Contains("must be a string", StringComparison.OrdinalIgnoreCase))
        return string.Format(Resource1.Validation_WrongType, field);

    if (originalMessage.Contains("maximum length", StringComparison.OrdinalIgnoreCase))
        return string.Format(Resource1.Validation_MaxLength, field);

    if (originalMessage.Contains("must be between", StringComparison.OrdinalIgnoreCase))
        return string.Format(Resource1.Validation_OutOfRange, field);

    if (originalMessage.Contains("not a valid e-mail address", StringComparison.OrdinalIgnoreCase))
        return string.Format(Resource1.Validation_InvalidEmail, field);

    return string.Format(Resource1.Validation_InvalidValue, field);
}

/// <summary>
/// Handler hỗ trợ Dapper tự động map TimeOnly khi Insert/Update/Select.
/// </summary>
public class TimeOnlyTypeHandler : SqlMapper.TypeHandler<TimeOnly>
{
    public override void SetValue(IDbDataParameter parameter, TimeOnly value)
    {
        parameter.DbType = DbType.Time;
        // Gán trực tiếp value (Npgsql 6.0+ hỗ trợ TimeOnly)
        parameter.Value = value;
    }

    public override TimeOnly Parse(object value)
    {
        if (value is TimeOnly timeOnly) return timeOnly;
        if (value is TimeSpan timeSpan) return TimeOnly.FromTimeSpan(timeSpan);
        if (TimeOnly.TryParse(value?.ToString(), out var result)) return result;
        return default;
    }
}
