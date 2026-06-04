using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api.Data;
using Api.Model;
using Microsoft.EntityFrameworkCore;

namespace Api.Routes
{
    public static class ApiRoutes
    {
        public static void Routes(this WebApplication app)
        {
            var route = app.MapGroup("api"); //do tipo RouteGroupBuilder

            route.MapPost("", async (ApiContext ctx, ApiRequest req) =>
            {
                var newPerson = new ApiModel(req.name, req.age);

                await ctx.AddAsync(newPerson);
                await ctx.SaveChangesAsync();

                return Results.Ok("Novo usuário adicionado com sucesso!");
            });

            route.MapGet("", async (ApiContext ctx) =>
            {
                var listTable = await ctx.Api.ToListAsync();

                if (listTable != null) return Results.Ok(listTable);
                return Results.NotFound("Tabela vazia!");
            });

            route.MapPut("{id:guid}", async (Guid id, ApiContext ctx, ApiRequest req) =>
            {
                var person = await ctx.Api.FirstOrDefaultAsync(x => x.Id == id);

                if (person == null)
                    return Results.NotFound("Não tem esse rapaz não!");

                person.ChangeName(req.name);
                person.ChangeAge(req.age);
                await ctx.SaveChangesAsync();

                return Results.Ok($"Atualizou tudo!");
            });

            route.MapDelete("{id}", async (Guid id, ApiContext ctx) =>
            {
                var person = await ctx.Api.FindAsync(id);

                if (person == null) return Results.NotFound("Não tem esse rapaz não!");

                ctx.Api.Remove(person);
                await ctx.SaveChangesAsync();

                return Results.Ok("Deu certo, deletado!");
            });

            route.MapPatch("{id:guid}", async (Guid id, string name, ApiContext ctx) =>
            {
                var person = await ctx.Api.FindAsync(id);

                if (person is not null)
                    person.ChangeName(name);

                await ctx.SaveChangesAsync();

                return Results.Ok(person);
            });

        }
    }
}