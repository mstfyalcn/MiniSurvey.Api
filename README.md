

---Swagger için Endpoint test senaryoları json Örnekleri:

*1)POST /api/Auth/register

{
  "username": "testuser",
  "password": "1234"
}

*2)POST /api/Auth/login

{
  "username": "testuser",
  "password": "1234"
}



*3)POST /api/Surveys (createdBy, id, createdAt gibi alanlar GÖNDERİLMEZ; bunlar server tarafından otomatik atanır)

 {
  "title": "En sevdiğiniz dil?",          
  "options": [
    { "text": "C#" },
    { "text": "Js" }
  ]
}


*4)POST /api/Surveys/{surveyId}/vote/{optionId}  (parametre olarak surveyId ve optionId girin body yoktur, JWT token zorunludur.)

*5)GET /api/Surveys/{surveyId}/results   (parametre olarak surveyId girin body yoktur,JWT token zorunludur..)

*6)GET /api/Surveys/my   (Hiçbir parametre gerekmez, doğrudan "try it out" yapabilirsiniz,JWT token zorunludur   .)


----