all: videos

videos: main.cs
	dotnet publish -c Release /p:PublishSingleFile=true
	mv bin/Release/net8.0/linux-x64/publish/videos .

install: videos
	cp videos /usr/local/bin

uninstall:
	rm -f /usr/local/bin/videos

clean:
	rm -f videos
