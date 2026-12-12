export interface Layer20Options { visible: boolean; opacity: number; }
export class Layer20 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer20Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
