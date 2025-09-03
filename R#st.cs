/*
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;

var app = WebApplication.Create(args);

// "Banco de dados" em memória
var funcionarios = new List<Funcionario0>
{
    new Funcionario0 { Id = 1, Nome = "Marcelo", Idade = 22, Salario = 4000 },
    new Funcionario0 { Id = 2, Nome = "Nehara", Idade = 24, Salario = 4500 }
};

// ================= GET: lista todos os funcionários =================
app.MapGet("/funcionarios", () => Results.Json(funcionarios));

// ================= GET por ID =================
app.MapGet("/funcionarios/{id}", (int id) =>
{
    var func = funcionarios.Find(f => f.Id == id);
    return func is not null ? Results.Json(func) : Results.NotFound();
});

// ================= POST: cria novo funcionário =================
app.MapPost("/funcionarios", (Funcionario0 novoFunc) =>
{
    novoFunc.Id = funcionarios.Count + 1; // gera ID simples
    funcionarios.Add(novoFunc);
    return Results.Created($"/funcionarios/{novoFunc.Id}", novoFunc);
});

// ================= PUT: atualiza funcionário =================
app.MapPut("/funcionarios/{id}", (int id, Funcionario0 atualizacao) =>
{
    var func = funcionarios.Find(f => f.Id == id);
    if (func == null) return Results.NotFound();

    func.Nome = atualizacao.Nome;
    func.Idade = atualizacao.Idade;
    func.Salario = atualizacao.Salario;

    return Results.Ok(func);
});

// ================= DELETE: remove funcionário =================
app.MapDelete("/funcionarios/{id}", (int id) =>
{
    var func = funcionarios.Find(f => f.Id == id);
    if (func == null) return Results.NotFound();

    funcionarios.Remove(func);
    return Results.Ok();
});

app.Run();
class Funcionario0
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public int Idade { get; set; }
    public double Salario { get; set; }
}
*/