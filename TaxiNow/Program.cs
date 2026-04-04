using System;
using TaxiNow.Enums;
using TaxiNow.Services;

Language chosen = LanguageService.ChooseLanguage();
LanguageService lang = new LanguageService();
lang.SetLanguage(chosen);

Console.WriteLine(lang.GetText("welcome"));
Console.WriteLine(lang.GetText("choose_type"));
Console.WriteLine(lang.GetText("standard"));
Console.WriteLine(lang.GetText("rosa"));