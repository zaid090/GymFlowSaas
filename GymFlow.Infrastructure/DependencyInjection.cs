using GymFlow.Application.Interfaces;
using GymFlow.Infrastructure.Data;
using GymFlow.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GymFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GymFlowDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IAssignmentService, AssignmentService>();
        services.AddScoped<IProspectService, ProspectService>();
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
