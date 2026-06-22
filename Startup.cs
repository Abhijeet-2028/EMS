using System;
using System.Linq;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagementSystem
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            var databaseProvider = Configuration["DatabaseProvider"] ?? "Sqlite";
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                if (databaseProvider.Equals("Oracle", StringComparison.OrdinalIgnoreCase))
                {
                    options.UseOracle(Configuration.GetConnectionString("OracleEMSConnection"));
                }
                else
                {
                    options.UseSqlite(Configuration.GetConnectionString("EMSConnection"));
                }
            });

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddSession(options =>
            {
                options.IdleTimeout = System.TimeSpan.FromMinutes(Configuration.GetValue<int>("Session:IdleTimeoutMinutes", 30));
                options.Cookie.HttpOnly = true;
            });

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.AccessDeniedPath = "/Account/Login";
                    options.ExpireTimeSpan = System.TimeSpan.FromMinutes(Configuration.GetValue<int>("Session:IdleTimeoutMinutes", 30));
                    options.SlidingExpiration = true;
                });

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseSession();
            app.UseAuthentication();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Account}/{action=Login}/{id?}");
            });

            InitializeDatabase(app.ApplicationServices);
        }

        private static void InitializeDatabase(IServiceProvider serviceProvider)
        {
            using (var scope = serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();

                if (context.Users.Any())
                {
                    return;
                }

                var depts = new[]
                {
                    new Department { DeptName = "Engineering",  CreatedAt = DateTime.Now },
                    new Department { DeptName = "Human Resources", CreatedAt = DateTime.Now },
                    new Department { DeptName = "Finance",      CreatedAt = DateTime.Now },
                    new Department { DeptName = "Marketing",    CreatedAt = DateTime.Now },
                    new Department { DeptName = "Operations",   CreatedAt = DateTime.Now },
                };
                context.Departments.AddRange(depts);
                context.SaveChanges();

                // Designations
                var desigs = new[]
                {
                    new Designation { DesigName = "Software Engineer",   DeptId = 1, CreatedAt = DateTime.Now },
                    new Designation { DesigName = "Senior Engineer",     DeptId = 1, CreatedAt = DateTime.Now },
                    new Designation { DesigName = "HR Manager",          DeptId = 2, CreatedAt = DateTime.Now },
                    new Designation { DesigName = "Finance Analyst",     DeptId = 3, CreatedAt = DateTime.Now },
                    new Designation { DesigName = "Marketing Lead",      DeptId = 4, CreatedAt = DateTime.Now },
                    new Designation { DesigName = "Operations Manager",  DeptId = 5, CreatedAt = DateTime.Now },
                };
                context.Designations.AddRange(desigs);
                context.SaveChanges();

                // Employees
                var employees = new[]
                {
                    new Employee { FirstName="Alice",   LastName="Johnson",  Email="alice@ems.dev",   Phone="9876543210", DateOfBirth=new DateTime(1990,3,15), DateOfJoining=new DateTime(2020,1,10), Gender="Female", DeptId=1, DesigId=1, Salary=75000, Status="Active",   Address="12 Main St", CreatedAt=DateTime.Now },
                    new Employee { FirstName="Bob",     LastName="Smith",    Email="bob@ems.dev",     Phone="9876543211", DateOfBirth=new DateTime(1988,7,22), DateOfJoining=new DateTime(2019,3,5),  Gender="Male",   DeptId=1, DesigId=2, Salary=95000, Status="Active",   Address="34 Oak Ave", CreatedAt=DateTime.Now },
                    new Employee { FirstName="Carol",   LastName="Williams", Email="carol@ems.dev",   Phone="9876543212", DateOfBirth=new DateTime(1992,11,8), DateOfJoining=new DateTime(2021,6,1),  Gender="Female", DeptId=2, DesigId=3, Salary=68000, Status="Active",   Address="56 Pine Rd", CreatedAt=DateTime.Now },
                    new Employee { FirstName="David",   LastName="Brown",    Email="david@ems.dev",   Phone="9876543213", DateOfBirth=new DateTime(1985,5,14), DateOfJoining=new DateTime(2018,9,20), Gender="Male",   DeptId=3, DesigId=4, Salary=82000, Status="Active",   Address="78 Elm Blvd", CreatedAt=DateTime.Now },
                    new Employee { FirstName="Eva",     LastName="Davis",    Email="eva@ems.dev",     Phone="9876543214", DateOfBirth=new DateTime(1995,2,28), DateOfJoining=new DateTime(2022,2,14), Gender="Female", DeptId=4, DesigId=5, Salary=72000, Status="Active",   Address="90 Cedar Ln", CreatedAt=DateTime.Now },
                    new Employee { FirstName="Frank",   LastName="Miller",   Email="frank@ems.dev",   Phone="9876543215", DateOfBirth=new DateTime(1983,9,3),  DateOfJoining=new DateTime(2017,4,11), Gender="Male",   DeptId=5, DesigId=6, Salary=88000, Status="Active",   Address="23 Birch Way", CreatedAt=DateTime.Now },
                    new Employee { FirstName="Grace",   LastName="Wilson",   Email="grace@ems.dev",   Phone="9876543216", DateOfBirth=new DateTime(1993,12,19),DateOfJoining=new DateTime(2021,11,3), Gender="Female", DeptId=1, DesigId=1, Salary=71000, Status="Active",   Address="45 Maple Dr", CreatedAt=DateTime.Now },
                    new Employee { FirstName="Henry",   LastName="Moore",    Email="henry@ems.dev",   Phone="9876543217", DateOfBirth=new DateTime(1987,6,7),  DateOfJoining=new DateTime(2019,8,25), Gender="Male",   DeptId=2, DesigId=3, Salary=66000, Status="Inactive", Address="67 Walnut Ct", CreatedAt=DateTime.Now },
                };
                context.Employees.AddRange(employees);
                context.SaveChanges();

                // Admin user: admin / admin123
                var adminUser = new User
                {
                    EmpId = 1,
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "Admin",
                    IsActive = true
                };
                context.Users.Add(adminUser);

                // Leave Requests
                var leaves = new[]
                {
                    new LeaveRequest { EmpId=2, LeaveType="Sick Leave",   FromDate=DateTime.Today.AddDays(1),  ToDate=DateTime.Today.AddDays(3),  TotalDays=3, Reason="Flu recovery",       Status="Pending",  AppliedOn=DateTime.Now.AddDays(-1) },
                    new LeaveRequest { EmpId=5, LeaveType="Annual Leave", FromDate=DateTime.Today.AddDays(5),  ToDate=DateTime.Today.AddDays(10), TotalDays=6, Reason="Family vacation",    Status="Pending",  AppliedOn=DateTime.Now.AddDays(-2) },
                    new LeaveRequest { EmpId=7, LeaveType="Casual Leave", FromDate=DateTime.Today.AddDays(2),  ToDate=DateTime.Today.AddDays(2),  TotalDays=1, Reason="Personal work",      Status="Pending",  AppliedOn=DateTime.Now.AddDays(-1) },
                    new LeaveRequest { EmpId=3, LeaveType="Annual Leave", FromDate=DateTime.Today.AddDays(-5), ToDate=DateTime.Today.AddDays(-3), TotalDays=3, Reason="Vacation",           Status="Approved", AppliedOn=DateTime.Now.AddDays(-7), ApprovedBy=6 },
                    new LeaveRequest { EmpId=4, LeaveType="Sick Leave",   FromDate=DateTime.Today.AddDays(-2), ToDate=DateTime.Today.AddDays(-2), TotalDays=1, Reason="Doctor appointment", Status="Approved", AppliedOn=DateTime.Now.AddDays(-3), ApprovedBy=6 },
                };
                context.LeaveRequests.AddRange(leaves);

                // Today's Attendance
                var today = DateTime.Today;
                var attendances = new[]
                {
                    new Attendance { EmpId=1, AttendanceDate=today, Status="Present", CheckIn=today.AddHours(9),   CheckOut=today.AddHours(18) },
                    new Attendance { EmpId=2, AttendanceDate=today, Status="Present", CheckIn=today.AddHours(9.5), CheckOut=today.AddHours(18.5) },
                    new Attendance { EmpId=3, AttendanceDate=today, Status="Present", CheckIn=today.AddHours(8.5), CheckOut=today.AddHours(17.5) },
                    new Attendance { EmpId=4, AttendanceDate=today, Status="Present", CheckIn=today.AddHours(9),   CheckOut=today.AddHours(18) },
                    new Attendance { EmpId=5, AttendanceDate=today, Status="Late",    CheckIn=today.AddHours(10),  CheckOut=today.AddHours(19) },
                    new Attendance { EmpId=6, AttendanceDate=today, Status="Present", CheckIn=today.AddHours(9),   CheckOut=today.AddHours(18) },
                    new Attendance { EmpId=7, AttendanceDate=today, Status="Absent",  CheckIn=null,                CheckOut=null },
                };
                context.Attendances.AddRange(attendances);

                context.SaveChanges();
            }
        }
    }
}
