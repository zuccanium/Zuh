import * as path from "path";
import { workspace, ExtensionContext } from "vscode";
import { LanguageClient, LanguageClientOptions, ServerOptions } from "vscode-languageclient/node";

let client: LanguageClient;

export function activate(context: ExtensionContext) {
	const serverExecutable = context.asAbsolutePath(
		path.join("..", "..", "Zuh.Server", "bin", "Debug", "net10.0", "Zuh.Server")
	);

	console.log(serverExecutable);

	const serverOptions: ServerOptions = {
		run: { command: serverExecutable },
		debug: { command: serverExecutable }
	};

	const clientOptions: LanguageClientOptions = {
		documentSelector: [{ scheme: "file", language: "zuh" }]
	};

	client = new LanguageClient(
		"ZuhLanguageServer",
		"Zuh Language Server",
		serverOptions,
		clientOptions
	);

	client.start();
}

export function deactivate(): Thenable<void> | undefined {
	if (!client)
		return undefined;
    
	return client.stop();
}