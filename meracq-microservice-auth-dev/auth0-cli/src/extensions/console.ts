export {}

declare global {
   interface Console {
      blue: (message: string) => void;
      green: (message: string) => void;
      yellow: (message: string) => void;
      red: (message: string) => void;
   }
}

const reset = "\x1b[0m";
console.blue = (message) => console.log("\x1b[34m" + message + reset);
console.green = (message) => console.log("\x1b[32m" + message + reset);
console.yellow = (message) => console.log("\x1b[33m" + message + reset);
console.red = (message) => console.log("\x1b[31m" + message + reset);
