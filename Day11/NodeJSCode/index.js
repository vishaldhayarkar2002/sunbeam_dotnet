const http = require('http');

const server = http.createServer((request, response)=>{
    if(request.url.includes('home'))
    {
               response.write(`<html>
                            <head>
                                <title>Home</title>
                            </head>
                            <body>
                                <h1>Welcome Home</h1>
                            </body>
                        </html>`);
        response.end();
    }
    else if(request.url.includes('about'))
    {
        response.write(`<html>
                            <head>
                                <title>About Us</title>
                            </head>
                            <body>
                                <h1>This is about us</h1>
                            </body>
                        </html>`);
        response.end();
    }
    else
    {
              response.write(`<html>
                            <head>
                                <title>ELSE</title>
                            </head>
                            <body>
                                <h1>Something else!</h1>
                            </body>
                        </html>`);
        response.end();
    }
});

server.listen(9999, ()=>{console.log("server started..")})