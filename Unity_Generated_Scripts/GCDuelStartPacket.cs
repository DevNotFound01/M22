// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDuelStartPacket : IMessage<GCDuelStartPacket>
    {
        private static readonly MessageParser<GCDuelStartPacket> _parser = new MessageParser<GCDuelStartPacket>(() => new GCDuelStartPacket());
        
        public static MessageParser<GCDuelStartPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDuelStartPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<uint> vids_ = new Google.Protobuf.Collections.RepeatedField<uint>();
        public Google.Protobuf.Collections.RepeatedField<uint> Vids { get { return vids_; } }

        public GCDuelStartPacket Clone() { return new GCDuelStartPacket(this); }

        public GCDuelStartPacket(GCDuelStartPacket other) : this()
        {
            vids_.Add(other.vids_);
        }

        public override bool Equals(object other) { return Equals(other as GCDuelStartPacket); }
        
        public bool Equals(GCDuelStartPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDuelStartPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
