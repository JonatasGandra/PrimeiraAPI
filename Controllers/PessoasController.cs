using Microsoft.AspNetCore.Mvc;
using PrimeiraAPI.Models;
using System.Linq;
using System.Collections.Generic;

namespace PrimeiraAPI.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PessoasController : ControllerBase
	{
		private static List<Pessoa> pessoas = new List<Pessoa>();

		
		[HttpGet]
		public List<Pessoa> Get()
		{
			return pessoas;
		}

		
		[HttpPost]
		public IActionResult Post(Pessoa pessoa)
		{
			pessoa.Id = pessoas.Count + 1;
			pessoas.Add(pessoa);

			return Ok(pessoa);
		}

		
		[HttpPut("{id}")]
		public IActionResult Put(int id, Pessoa pessoaAtualizada)
		{
			var pessoa = pessoas.FirstOrDefault(p => p.Id == id);

			if (pessoa == null)
				return NotFound();

			pessoa.Nome = pessoaAtualizada.Nome;
			pessoa.Idade = pessoaAtualizada.Idade;

			return Ok(pessoa);
		}

		
		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			var pessoa = pessoas.FirstOrDefault(p => p.Id == id);

			if (pessoa == null)
				return NotFound();

			pessoas.Remove(pessoa);
			return NoContent();
		}
	}
}
