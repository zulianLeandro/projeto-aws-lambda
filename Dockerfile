# Usa uma imagem base oficial da Microsoft com o SDK do .NET
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Define o diretório de trabalho dentro do contêiner
WORKDIR /src

# Copia o arquivo de projeto e restaura as dependências
COPY ImagemProcessor/src/ImagemProcessor/ImagemProcessor.csproj ./ImagemProcessor/src/ImagemProcessor/
RUN dotnet restore ImagemProcessor/src/ImagemProcessor/ImagemProcessor.csproj

# Copia todo o código do projeto
COPY . .

# Publica a aplicação em modo de Release
WORKDIR /src/ImagemProcessor/src/ImagemProcessor
RUN dotnet publish -c Release -o /app/publish

# Usa uma imagem runtime leve para o deploy
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Define o ponto de entrada da função Lambda
ENTRYPOINT ["dotnet", "ImagemProcessor.dll"]