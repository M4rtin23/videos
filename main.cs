using System.Xml;

List<string> IDs = [
];

List<string> playlistIDs = [
];

foreach(string id in IDs){
	XmlDocument myXmlDocument = new XmlDocument();
	myXmlDocument.Load("https://www.youtube.com/feeds/videos.xml?channel_id="+id);
	XmlNode node = myXmlDocument.DocumentElement?["entry"];
	Console.WriteLine("## "+node["author"]["name"].InnerText);

	for(;node != null; node = node.NextSibling){
		Console.WriteLine("\n["+node["title"].InnerText+"](https://www.youtube.com/watch?v="+node["yt:videoId"].InnerText+")");
	}
}

foreach(string id in playlistIDs){
	XmlDocument myXmlDocument = new XmlDocument();
	myXmlDocument.Load("https://www.youtube.com/feeds/videos.xml?playlist_id="+id);
	XmlNode node = myXmlDocument.DocumentElement?["entry"];
	Console.WriteLine("## "+node["author"]["name"].InnerText);

	for(;node != null; node = node.NextSibling){
		Console.WriteLine("\n["+node["title"].InnerText+"](https://www.youtube.com/watch?v="+node["yt:videoId"].InnerText+")");
	}
}
