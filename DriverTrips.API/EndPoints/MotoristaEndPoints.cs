using DriverTrips.API.Data;
using DriverTrips.API.DTOs.Motorista;
using DriverTrips.API.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DriverTrips.API.EndPoints
{
    public static class MotoristaEndPoints
    {
        public static void MapMotoristaEndPoints(this WebApplication app)
        {
            app.MapPost("/motorista", async (MotoristaCreateDTO dto, AppDbContext db) =>
            {
                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(dto);
                var valido = Validator.TryValidateObject(
                    dto,
                    contexto,
                    resultados,
                    true
                    );

                if (!valido)
                    return Results.BadRequest(resultados);

                Motorista motorista = new Motorista
                {
                    Nome = dto.Nome,
                    Email = dto.Email
                };

                db.Motoristas.Add(motorista);
                await db.SaveChangesAsync();

                return Results.Created($"/motorista/{motorista.Id}", motorista);
            });

            app.MapPut("/motorista/{id}", async (int id, MotoristaUpdateDTO dto, AppDbContext db) =>
            {
                var motorista = await db.Motoristas.FindAsync(id);
                if (motorista == null)
                    return Results.NotFound();

                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(dto);
                var valido = Validator.TryValidateObject(
                    dto,
                    contexto,
                    resultados,
                    true
                    );

                if (!valido)
                    return Results.BadRequest(resultados);

                motorista.Nome = dto.Nome;
                motorista.Email = dto.Email;

                db.Motoristas.Update(motorista);
                await db.SaveChangesAsync();

                return Results.Ok(dto);
            });

            app.MapPatch("/motorista/nome/{id}", async (int id, MotoristaUpdateDTO dto, AppDbContext db) =>
            {
                var motorista = await db.Motoristas.FindAsync(id);
                if (motorista == null)
                    return Results.NotFound();

                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(dto);
                var valido = Validator.TryValidateObject(
                    dto,
                    contexto,
                    resultados,
                    true
                    );

                if (!valido)
                    return Results.BadRequest(resultados);

                motorista.Nome = dto.Nome;

                db.Motoristas.Update(motorista);
                await db.SaveChangesAsync();

                return Results.Ok(dto);
            });

            app.MapPatch("/motorista/email/{id}", async (int id, MotoristaUpdateDTO dto, AppDbContext db) =>
            {
                var motorista = await db.Motoristas.FindAsync(id);
                if (motorista == null)
                    return Results.NotFound();

                var resultados = new List<ValidationResult>();
                var contexto = new ValidationContext(dto);
                var valido = Validator.TryValidateObject(
                    dto,
                    contexto,
                    resultados,
                    true
                    );

                if (!valido)
                    return Results.BadRequest(resultados);

                motorista.Email = dto.Email;

                db.Motoristas.Update(motorista);
                await db.SaveChangesAsync();

                return Results.Ok(dto);
            });

            app.MapGet("/motorista", async (AppDbContext db) =>
            {
                var motoristas = await db.Motoristas.ToListAsync();
                if (motoristas.Count == 0)
                    return Results.Ok();
                
                var listaDTO = motoristas.Select(m => new MotoristaReadDTO
                {
                    Id = m.Id,
                    Nome = m.Nome,
                    Email = m.Email
                }).ToList();

                return Results.Ok(listaDTO);
            });

            app.MapGet("/motorista/{id}", async (int id, AppDbContext db) =>
            {
                var motorista = await db.Motoristas.FindAsync(id);
                if (motorista == null)
                    return Results.NotFound();

                var dto = new MotoristaReadDTO
                {
                    Id = motorista.Id,
                    Nome = motorista.Nome,
                    Email = motorista.Email
                };

                return Results.Ok(dto);
            });
        }
    }
}
