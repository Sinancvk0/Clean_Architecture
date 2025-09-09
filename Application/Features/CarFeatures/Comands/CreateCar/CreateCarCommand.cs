using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.CarFeatures.Comands.CreateCar
{
	public sealed record CreateCarCommand(
		string Name,
		string Model,
		int EnginePower
		):IRequest<>;  
	

}
