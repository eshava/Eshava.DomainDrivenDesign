using System;
using System.Linq;
using System.Text.Json;
using Eshava.DomainDrivenDesign.Application.PartialPut;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Eshava.Test.DomainDrivenDesign.Application.PartialPut
{
	[TestClass, TestCategory("Application.PartialPut")]
	public class PartialPutDocumentConverterTest
	{
		private const string JSON = "{\"patch\":{\"start\":\"08:00\",\"end\":\"18:30:15\",\"day\":\"2026-12-24\",\"optionalDay\":null}}";

		[TestMethod]
		public void TextJsonKeepsDatesAndTimesOfDayTest()
		{
			var options = new JsonSerializerOptions();
			options.Converters.Add(new PartialPutDocumentConverterTextJsonFactory());

			AssertOperations(JsonSerializer.Deserialize<PartialPutDocument<OpeningDto>>(JSON, options));
		}

		[TestMethod]
		public void NewtonsoftJsonKeepsDatesAndTimesOfDayTest()
		{
			AssertOperations(Newtonsoft.Json.JsonConvert.DeserializeObject<PartialPutDocument<OpeningDto>>(JSON, new PartialPutDocumentConverterNewtonsoftJson()));
		}

		private static void AssertOperations(PartialPutDocument<OpeningDto> document)
		{
			var values = document.Operations.ToDictionary(operation => operation.PropertyName, operation => operation.Value);

			Assert.AreEqual(4, values.Count);
			Assert.AreEqual(new TimeOnly(8, 0), values[nameof(OpeningDto.Start)]);
			Assert.AreEqual(new TimeOnly(18, 30, 15), values[nameof(OpeningDto.End)]);
			Assert.AreEqual(new DateOnly(2026, 12, 24), values[nameof(OpeningDto.Day)]);
			Assert.IsNull(values[nameof(OpeningDto.OptionalDay)]);
		}

		public class OpeningDto
		{
			public TimeOnly Start { get; set; }
			public TimeOnly? End { get; set; }
			public DateOnly Day { get; set; }
			public DateOnly? OptionalDay { get; set; }
		}
	}
}