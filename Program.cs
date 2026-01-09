
/*****************************************************************************
Escribir el archivo con File.WriteAllText
*****************************************************************************/
// string ruta = &quot;notas/mensaje.txt&quot;;
// string contenido = &quot;Hola, este es un archivo de prueba.\nSegunda línea.&quot;;
// File.WriteAllText(ruta, contenido);
// Console.WriteLine(&quot;Archivo creado y escrito correctamente.&quot;);

//Agregar texto con File.AppendAllText() en modo append

// string ruta = &quot;notas/lineas.txt&quot;;
// File.AppendAllText(ruta, &quot;Línea agregada con AppendAllText.\n&quot;);
// Console.WriteLine(&quot;Texto agregado al archivo.&quot;);
//Leer todo el archivo con File.ReadAllText()

// string ruta = &quot;notas/mensaje.txt&quot;;
// if (File.Exists(ruta)){
//     string texto = File.ReadAllText(ruta);
//     Console.WriteLine(&quot;Contenido del archivo:&quot;);
//     Console.WriteLine(texto);
// }else {
//     Console.WriteLine(&quot;El archivo no existe.&quot;);



string ruta = "/home/rodolfo/Documentos/Curso de C/c11bmanejodearchivos/TXT.txt";
string contenido = "Hola, este es un archivo de prueba.\nSegunda línea.";
File.WriteAllText(ruta, contenido);
Console.WriteLine("Archivo creado y escrito correctamente.");

    