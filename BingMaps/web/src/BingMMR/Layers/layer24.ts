export interface Layer24Options { visible: boolean; opacity: number; }
export class Layer24 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer24Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
