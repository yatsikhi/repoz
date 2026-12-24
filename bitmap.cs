private Bitmap? _image;

public Bitmap imageBitemap
{
    get
    {
        try
        {
            return _image ??= new Bitmap(AssetLoader.Open(
                new Uri($"avares://sixsixdemo/Assets/Images/{Image ?? "picture.png"}")));
        }
        catch
        {
            return new Bitmap(AssetLoader.Open(
                new Uri($"avares://sixsixdemo/Assets/Images/picture.png")));
        }
    }
}


string path = Path.GetFullPath("../../../config.txt", AppContext.BaseDirectory);

string connection = File.ReadAllText(path);

optionsBuilder.UseNpgsql(connection);
