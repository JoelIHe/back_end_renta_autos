# Imagen base de Windows con IIS y .NET Framework 4.8
FROM mcr.microsoft.com/dotnet/framework/aspnet:4.8

# Carpeta donde se copiará tu proyecto
WORKDIR /inetpub/wwwroot

# Copiar todo el contenido del proyecto al contenedor
COPY . .

# Exponer el puerto 80 para HTTP
EXPOSE 80
