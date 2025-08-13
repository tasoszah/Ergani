using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Ergani
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var credentials = File.ReadAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "credentials.txt"));

            var array = credentials.Split(",");

            var username = array[0];
            var password = array[1];
            
            var client = new ErganiClient(new ErganiCredentials(username, password, UserType.External), true);

            //var response = await client.PostDocumentsAsync(new CardsWrapperRequestModel()
            //{
            //    Cards = new CardsRequestModel()
            //    {
            //        Cards = new List<CardRequestModel>()
            //        {
            //            new CardRequestModel()
            //            {
            //                 Branch = "1",
            //                  Comments = "Test Comments",
            //                   VATNumber = "12313123",
            //                    Details = new CardDetailsWrapperRequestModel()
            //                    {
            //                        Details = new CardDetailsRequestModel()
            //                        {
            //                            CardDetails = new List<CardDetailRequestModel>()
            //                            {
            //                                new CardDetailRequestModel()
            //                                {
            //                                     VATNumber = "123123123",
            //                                     Date = DateTime.Now,
            //                                     FirstName = "John",
            //                                     LastName = "Doe",
            //                                     ReferenceDate = DateOnly.FromDateTime(DateTime.Now),
            //                                     Reason = "Test Reason",
            //                                     Type = "0"
            //                                }
            //                            }
            //                        }
            //                    }
            //            }
            //        }
            //    }
            //});
            var response = await client.PostDocumentAsync(new DocumentCardSubmissionRequestModel()
            {
                Branch = "1",
                Comments = "Test Comments",
                VATNumber = "12313123",
                Details = new List<DocumentCardDetailSubmissionRequestModel>()
                {
                    new DocumentCardDetailSubmissionRequestModel()
                    {
                         Date = DateTime.Now,
                         FirstName = "John",
                         LastName = "Doe",
                         ReferenceDate = DateOnly.FromDateTime(DateTime.Now),
                         Reason = "Test Reason",
                         Type = "0",
                         VATNumber = "123123123"
                    }
                }
            });

            //var response1 = await client.GetDocumentsAsync();

            var a = new EmployerWTOAnalyticsResponseModel();

            var json =
               """
                {
                  "title": "Δηλώσεις Κάρτας",
                  "json": {
                    "Cards": {
                      "Card": [
                        {
                          "f_afm_ergodoti": "f_afm_ergodoti",
                          "f_aa": "f_aa",
                          "f_comments": "f_comments",
                          "Details": {
                            "CardDetails": [
                              {
                                "f_afm": "f_afm",
                                "f_eponymo": "f_eponymo",
                                "f_onoma": "f_onoma",
                                "f_type": "0",
                                "f_reference_date": "2025-08-12",
                                "f_date": "2025-08-12T15:30:12.7686536+03:00",
                                "f_aitiologia": "f_aitiologia"
                              },
                              {
                                "f_afm": "f_afm",
                                "f_eponymo": "f_eponymo",
                                "f_onoma": "f_onoma",
                                "f_type": "0",
                                "f_reference_date": "2025-08-12",
                                "f_date": "2025-08-12T15:30:12.7686536+03:00",
                                "f_aitiologia": "f_aitiologia"
                              }
                            ]
                          }
                        },
                        {
                          "f_afm_ergodoti": "f_afm_ergodoti",
                          "f_aa": "f_aa",
                          "f_comments": "f_comments",
                          "Details": {
                            "CardDetails": [
                              {
                                "f_afm": "f_afm",
                                "f_eponymo": "f_eponymo",
                                "f_onoma": "f_onoma",
                                "f_type": "0",
                                "f_reference_date": "2025-08-12",
                                "f_date": "2025-08-12T15:30:12.7686536+03:00",
                                "f_aitiologia": "f_aitiologia"
                              },
                              {
                                "f_afm": "f_afm",
                                "f_eponymo": "f_eponymo",
                                "f_onoma": "f_onoma",
                                "f_type": "0",
                                "f_reference_date": "2025-08-12",
                                "f_date": "2025-08-12T15:30:12.7686536+03:00",
                                "f_aitiologia": "f_aitiologia"
                              }
                            ]
                          }
                        }
                      ]
                    }
                  },
                  "propertiesInfo": [
                    {
                      "name": "f_afm_ergodoti",
                      "title": "ΑΡΙΘΜΟΣ ΦΟΡΟΛΟΓΙΚΟΥ ΜΗΤΡΩΟΥ (Α.Φ.Μ.)",
                      "restrictions": [
                        {
                          "name": "pattern",
                          "value": "([0-9]){9}"
                        },
                        {
                          "name": "length",
                          "value": "9"
                        }
                      ]
                    },
                    {
                      "name": "f_aa",
                      "title": "Α/Α ΠΑΡΑΡΤΗΜΑΤΟΣ",
                      "restrictions": [
                        {
                          "name": "pattern",
                          "value": "[0-9]{1,5}"
                        }
                      ]
                    },
                    {
                      "name": "f_comments",
                      "title": "ΣΧΟΛΙΑ",
                      "restrictions": [
                        {
                          "name": "maxLength",
                          "value": "200"
                        }
                      ]
                    },
                    {
                      "name": "f_afm",
                      "title": "ΑΡΙΘΜΟΣ ΦΟΡΟΛΟΓΙΚΟΥ ΜΗΤΡΩΟΥ (Α.Φ.Μ.)",
                      "restrictions": [
                        {
                          "name": "pattern",
                          "value": "([0-9]){9}"
                        },
                        {
                          "name": "length",
                          "value": "9"
                        }
                      ]
                    },
                    {
                      "name": "f_eponymo",
                      "title": "ΕΠΩΝΥΜΟ",
                      "restrictions": [
                        {
                          "name": "maxLength",
                          "value": "50"
                        }
                      ]
                    },
                    {
                      "name": "f_onoma",
                      "title": "ΟΝΟΜΑ",
                      "restrictions": [
                        {
                          "name": "maxLength",
                          "value": "30"
                        }
                      ]
                    },
                    {
                      "name": "f_type",
                      "title": "Τύπος Κίνησης (0) ΕΙΣΟΔΟΣ (1) ΕΞΟΔΟΣ",
                      "restrictions": [
                        {
                          "name": "enumeration",
                          "value": "0"
                        },
                        {
                          "name": "enumeration",
                          "value": "1"
                        }
                      ]
                    },
                    {
                      "name": "f_reference_date",
                      "title": "ΗΜ/ΝΙΑ Αναφοράς",
                      "restrictions": []
                    },
                    {
                      "name": "f_date",
                      "title": "ΗΜ/ΝΙΑ Κίνησης",
                      "restrictions": []
                    },
                    {
                      "name": "f_aitiologia",
                      "title": "ΚΩΔΙΚΟΣ ΑΙΤΙΟΛΟΓΙΑΣ (Σε περίπτωση Εκπρόθεσμου)",
                      "restrictions": [
                        {
                          "name": "pattern",
                          "value": "([0-9]{1,10})|([ ]*)"
                        }
                      ]
                    }
                  ]
                }
                
                """;

            var model = JsonConvert.DeserializeObject<ErganiJSONWrapperResponseModel<DocumentCardsResponseModel>>(json)!;

            Console.WriteLine("Hello World!");

        }
    }
}
