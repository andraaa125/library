dotnet tool install -g dotnet-ef
dotnet ef dbcontext scaffold "Host=ep-odd-truth-agmceumf-pooler.c-2.eu-central-1.aws.neon.tech;Database=neondb;Username=neondb_owner;Password=npg_tPhTIm0ga5Xp;Ssl Mode=Require" Npgsql.EntityFrameworkCore.PostgreSQL --context MyDbContext --no-onconfiguring --schema library --force
