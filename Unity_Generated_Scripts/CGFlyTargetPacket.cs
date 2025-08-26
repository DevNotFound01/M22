// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGFlyTargetPacket : IMessage<CGFlyTargetPacket>
    {
        private static readonly MessageParser<CGFlyTargetPacket> _parser = new MessageParser<CGFlyTargetPacket>(() => new CGFlyTargetPacket());
        
        public static MessageParser<CGFlyTargetPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGFlyTargetPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint target_vid_;
        public uint TargetVid
        {
            get { return target_vid_; }
            set { target_vid_ = value; }
        }

        private uint x_;
        public uint X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private uint y_;
        public uint Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public CGFlyTargetPacket Clone() { return new CGFlyTargetPacket(this); }

        public CGFlyTargetPacket(CGFlyTargetPacket other) : this()
        {
            target_vid_ = other.target_vid_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as CGFlyTargetPacket); }
        
        public bool Equals(CGFlyTargetPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGFlyTargetPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
