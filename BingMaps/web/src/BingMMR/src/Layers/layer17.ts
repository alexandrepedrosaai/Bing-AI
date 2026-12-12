export interface Layer17Options { visible: boolean; opacity: number; }
export class Layer17 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer17Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
