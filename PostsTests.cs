using System.Net;
using System.Text.Json;
using NUnit.Framework;

namespace ApiTests;

public class PostsTests
{
    private const string BaseUrl = "https://jsonplaceholder.typicode.com";
    private HttpClient client = new HttpClient();

    //Після всіх тестів закриваємо клієнт, щоб не займати ресурси
    [OneTimeTearDown]
    public void CloseClient()
    {
        client.Dispose();
    }

    // Тест 1: перевірка на існуючі пости, всі мають бути
    [TestCase(1)]
    [TestCase(50)]
    [TestCase(100)]
    public async Task GetPost_ExistingId_ReturnsStatus200(int postId)
    {
        var response = await client.GetAsync(BaseUrl + "/posts/" + postId);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    // Тест 2: перевірка на неіснуючий пост, бо їх тільки від 1 до 100
    [Test]
    public async Task GetPost_NonExistingId_ReturnsStatus404()
    {
        var response = await client.GetAsync(BaseUrl + "/posts/9999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    // Тест 3: у відповіді на пост 1 правильні поля.
    [Test]
    public async Task GetPost1_ReturnsCorrectFields()
    {
        var response = await client.GetAsync(BaseUrl + "/posts/1");
        var text = await response.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(text);

        var id = json.RootElement.GetProperty("id").GetInt32();
        var title = json.RootElement.GetProperty("title").GetString();

        Assert.That(id, Is.EqualTo(1));
        Assert.That(title, Is.Not.Empty);
    }
}