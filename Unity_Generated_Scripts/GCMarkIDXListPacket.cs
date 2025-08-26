// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMarkIDXListPacket : IMessage<GCMarkIDXListPacket>
    {
        private static readonly MessageParser<GCMarkIDXListPacket> _parser = new MessageParser<GCMarkIDXListPacket>(() => new GCMarkIDXListPacket());
        
        public static MessageParser<GCMarkIDXListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMarkIDXListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint guild_id_;
        public uint GuildId
        {
            get { return guild_id_; }
            set { guild_id_ = value; }
        }

        private uint mark_id_;
        public uint MarkId
        {
            get { return mark_id_; }
            set { mark_id_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Element> elems_ = new Google.Protobuf.Collections.RepeatedField<Element>();
        public Google.Protobuf.Collections.RepeatedField<Element> Elems { get { return elems_; } }

        public GCMarkIDXListPacket Clone() { return new GCMarkIDXListPacket(this); }

        public GCMarkIDXListPacket(GCMarkIDXListPacket other) : this()
        {
            guild_id_ = other.guild_id_;
            mark_id_ = other.mark_id_;
            elems_.Add(other.elems_);
        }

        public override bool Equals(object other) { return Equals(other as GCMarkIDXListPacket); }
        
        public bool Equals(GCMarkIDXListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMarkIDXListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
