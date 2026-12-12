using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace RegExam121226.DTO
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]

        public string? AccessToken { get; set; }
    }
}
