export interface Layer07Options { visible: boolean; opacity: number; }
export class Layer07 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer07Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
